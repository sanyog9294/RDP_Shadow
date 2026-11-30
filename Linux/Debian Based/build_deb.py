#!/usr/bin/env python3
"""
RDP Shadow - Cross-Platform Debian (.deb) Package Builder
Builds authentic Debian .deb binary packages on any operating system (Linux or Windows)
using Python's standard tarfile, gzip, and GNU ar archive format.
Fully complies with Debian dpkg directory hierarchy specifications.
"""

import os
import sys
import io
import time
import tarfile
import gzip

BASE_DIR = os.path.dirname(os.path.abspath(__file__))
SRC_DIR = os.path.join(BASE_DIR, "src")
PACKAGING_DIR = os.path.join(BASE_DIR, "packaging")
STABLE_DIR = os.path.join(BASE_DIR, "Stable")
DEB_FILENAME = "rdp-shadow_1.0.0_amd64.deb"
OUTPUT_DEB = os.path.join(STABLE_DIR, DEB_FILENAME)

def make_ar_header(filename: str, size: int, mode: int = 0o100644, mtime: int = None) -> bytes:
    """Creates a standard 60-byte GNU ar entry header."""
    if mtime is None:
        mtime = int(time.time())
    
    # In GNU ar, filename ends with / and is padded with spaces to 16 chars
    fn_field = f"{filename}/".ljust(16)[:16]
    mtime_field = str(mtime).ljust(12)[:12]
    uid_field = "0".ljust(6)[:6]
    gid_field = "0".ljust(6)[:6]
    mode_field = oct(mode)[2:].rjust(6, "0").ljust(8)[:8]
    size_field = str(size).ljust(10)[:10]
    trailer = b"`\n"

    header = (
        fn_field.encode("ascii") +
        mtime_field.encode("ascii") +
        uid_field.encode("ascii") +
        gid_field.encode("ascii") +
        mode_field.encode("ascii") +
        size_field.encode("ascii") +
        trailer
    )
    if len(header) != 60:
        raise ValueError(f"Invalid header size: {len(header)}")
    return header

def build_control_tar() -> bytes:
    """Builds gzip-compressed control.tar.gz with proper root dir."""
    buf = io.BytesIO()
    mtime = int(time.time())
    with tarfile.open(fileobj=buf, mode="w:gz") as tar:
        # Directory entry: ./
        ti = tarfile.TarInfo(name="./")
        ti.type = tarfile.DIRTYPE
        ti.mode = 0o755
        ti.uname = "root"
        ti.gname = "root"
        ti.mtime = mtime
        tar.addfile(ti)

        # 1. control
        control_path = os.path.join(PACKAGING_DIR, "DEBIAN", "control")
        with open(control_path, "rb") as f:
            data = f.read().replace(b"\r\n", b"\n")
        ti = tarfile.TarInfo(name="./control")
        ti.type = tarfile.REGTYPE
        ti.size = len(data)
        ti.mode = 0o644
        ti.uname = "root"
        ti.gname = "root"
        ti.mtime = mtime
        tar.addfile(ti, io.BytesIO(data))

        # 2. postinst
        postinst_path = os.path.join(PACKAGING_DIR, "DEBIAN", "postinst")
        if os.path.exists(postinst_path):
            with open(postinst_path, "rb") as f:
                pdata = f.read().replace(b"\r\n", b"\n")
            ti = tarfile.TarInfo(name="./postinst")
            ti.type = tarfile.REGTYPE
            ti.size = len(pdata)
            ti.mode = 0o755
            ti.uname = "root"
            ti.gname = "root"
            ti.mtime = mtime
            tar.addfile(ti, io.BytesIO(pdata))

        # 3. prerm
        prerm_path = os.path.join(PACKAGING_DIR, "DEBIAN", "prerm")
        if os.path.exists(prerm_path):
            with open(prerm_path, "rb") as f:
                rdata = f.read().replace(b"\r\n", b"\n")
            ti = tarfile.TarInfo(name="./prerm")
            ti.type = tarfile.REGTYPE
            ti.size = len(rdata)
            ti.mode = 0o755
            ti.uname = "root"
            ti.gname = "root"
            ti.mtime = mtime
            tar.addfile(ti, io.BytesIO(rdata))

    return buf.getvalue()

def build_data_tar() -> bytes:
    """
    Builds gzip-compressed data.tar.gz.
    CRITICAL: Every parent directory MUST be added as an explicit tarfile.DIRTYPE entry
    in hierarchical top-down order before any files inside it are extracted by dpkg.
    """
    files_to_pack = {}
    mtime = int(time.time())

    # 1. /usr/bin/rdp-shadow
    sh_path = os.path.join(PACKAGING_DIR, "rdp-shadow.sh")
    with open(sh_path, "rb") as f:
        files_to_pack["./usr/bin/rdp-shadow"] = (f.read().replace(b"\r\n", b"\n"), 0o755)

    # 2. Desktop file
    desk_path = os.path.join(PACKAGING_DIR, "rdp-shadow.desktop")
    with open(desk_path, "rb") as f:
        files_to_pack["./usr/share/applications/rdp-shadow.desktop"] = (f.read().replace(b"\r\n", b"\n"), 0o644)

    # 3. Icons
    svg_path = os.path.join(SRC_DIR, "resources", "app.svg")
    if os.path.exists(svg_path):
        with open(svg_path, "rb") as f:
            files_to_pack["./usr/share/icons/hicolor/scalable/apps/rdp-shadow.svg"] = (f.read(), 0o644)

    png_path = os.path.join(SRC_DIR, "resources", "app.png")
    if os.path.exists(png_path):
        with open(png_path, "rb") as f:
            files_to_pack["./usr/share/icons/hicolor/256x256/apps/rdp-shadow.png"] = (f.read(), 0o644)

    # 4. Copyright
    lic_path = os.path.join(BASE_DIR, "..", "..", "LICENSE")
    if os.path.exists(lic_path):
        with open(lic_path, "rb") as f:
            files_to_pack["./usr/share/doc/rdp-shadow/copyright"] = (f.read().replace(b"\r\n", b"\n"), 0o644)

    # 5. Application payload (/usr/share/rdp-shadow/...)
    for root, _, files in os.walk(SRC_DIR):
        for file in files:
            full = os.path.join(root, file)
            rel = os.path.relpath(full, SRC_DIR).replace("\\", "/")
            target = f"./usr/share/rdp-shadow/{rel}"
            with open(full, "rb") as f:
                c = f.read()
            if file.endswith((".py", ".sh", ".desktop", ".txt")):
                c = c.replace(b"\r\n", b"\n")
            mode = 0o755 if file == "rdp_shadow.py" else 0o644
            files_to_pack[target] = (c, mode)

    # Discover all ancestor directories for every file
    dirs = set()
    dirs.add(".")
    for path in files_to_pack:
        parts = path.strip("/").split("/")
        cur = "."
        for p in parts[:-1]: # exclude filename
            if p and p != ".":
                cur = f"{cur}/{p}"
                dirs.add(cur)

    # Sort directories strictly by depth (number of slashes) and then name
    # This guarantees ./ comes before ./usr/, which comes before ./usr/share/, etc.
    sorted_dirs = sorted(dirs, key=lambda d: (d.count("/"), d))

    buf = io.BytesIO()
    with tarfile.open(fileobj=buf, mode="w:gz") as tar:
        # Step A: Add all directory entries first with DIRTYPE and mode 0755
        for d in sorted_dirs:
            dir_name = "./" if d == "." else f"{d}/"
            ti = tarfile.TarInfo(name=dir_name)
            ti.type = tarfile.DIRTYPE
            ti.mode = 0o755
            ti.uname = "root"
            ti.gname = "root"
            ti.mtime = mtime
            tar.addfile(ti)

        # Step B: Add all regular files
        for target_path in sorted(files_to_pack.keys()):
            content, mode = files_to_pack[target_path]
            ti = tarfile.TarInfo(name=target_path)
            ti.type = tarfile.REGTYPE
            ti.size = len(content)
            ti.mode = mode
            ti.uname = "root"
            ti.gname = "root"
            ti.mtime = mtime
            tar.addfile(ti, io.BytesIO(content))

    return buf.getvalue()

def build_deb():
    os.makedirs(STABLE_DIR, exist_ok=True)
    print(f"Building Debian package: {OUTPUT_DEB}...")

    # 1. debian-binary payload
    deb_binary = b"2.0\n"
    control_tgz = build_control_tar()
    data_tgz = build_data_tar()

    with open(OUTPUT_DEB, "wb") as deb:
        # AR Magic
        deb.write(b"!<arch>\n")

        # Entry 1: debian-binary
        deb.write(make_ar_header("debian-binary", len(deb_binary)))
        deb.write(deb_binary)
        if len(deb_binary) % 2 != 0:
            deb.write(b"\n")

        # Entry 2: control.tar.gz
        deb.write(make_ar_header("control.tar.gz", len(control_tgz)))
        deb.write(control_tgz)
        if len(control_tgz) % 2 != 0:
            deb.write(b"\n")

        # Entry 3: data.tar.gz
        deb.write(make_ar_header("data.tar.gz", len(data_tgz)))
        deb.write(data_tgz)
        if len(data_tgz) % 2 != 0:
            deb.write(b"\n")

    sz = os.path.getsize(OUTPUT_DEB)
    print(f"[OK] Successfully built Debian package: {OUTPUT_DEB} ({sz} bytes / {sz/1024:.1f} KB)")

    # Verify the package structure
    verify_deb(OUTPUT_DEB)

def verify_deb(deb_path: str):
    """Verifies that the generated .deb has correct AR entries and tar directories."""
    print(f"Verifying package integrity: {deb_path}...")
    with open(deb_path, "rb") as f:
        magic = f.read(8)
        assert magic == b"!<arch>\n", f"Invalid AR magic: {magic}"
        
        while True:
            hdr = f.read(60)
            if not hdr:
                break
            name = hdr[:16].decode("ascii").strip()
            size = int(hdr[48:58].decode("ascii").strip())
            content = f.read(size)
            if size % 2 != 0:
                f.read(1) # padding
            
            print(f"  -> AR Member: {name:16} (size: {size} bytes)")
            
            if name.startswith("data.tar.gz"):
                with tarfile.open(fileobj=io.BytesIO(content), mode="r:gz") as tar:
                    members = tar.getmembers()
                    dirs = [m.name for m in members if m.isdir()]
                    files = [m.name for m in members if m.isreg()]
                    print(f"     [OK] data.tar.gz has {len(dirs)} directories and {len(files)} files.")
                    # Assert critical directories exist
                    assert "./usr/share/rdp-shadow" in dirs or "usr/share/rdp-shadow" in dirs or "./usr/share/rdp-shadow/" in dirs, "Missing /usr/share/rdp-shadow directory!"
                    print("     [OK] Directory /usr/share/rdp-shadow is explicitly verified!")

if __name__ == "__main__":
    build_deb()
