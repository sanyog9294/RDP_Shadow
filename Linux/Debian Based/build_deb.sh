#!/usr/bin/env bash
# ==============================================================================
# RDP Shadow - Native Debian (.deb) Package Builder
# Builds rdp-shadow_1.0.0_amd64.deb using standard dpkg-deb on Linux
# ==============================================================================
set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" >/dev/null 2>&1 && pwd)"
BUILD_ROOT="/tmp/rdp-shadow-deb-build"
STABLE_DIR="${SCRIPT_DIR}/Stable"
DEB_NAME="rdp-shadow_1.0.0_amd64.deb"

echo "==> Preparing Debian build root: ${BUILD_ROOT}..."
rm -rf "${BUILD_ROOT}"
mkdir -p "${BUILD_ROOT}/DEBIAN"
mkdir -p "${BUILD_ROOT}/usr/bin"
mkdir -p "${BUILD_ROOT}/usr/share/rdp-shadow"
mkdir -p "${BUILD_ROOT}/usr/share/applications"
mkdir -p "${BUILD_ROOT}/usr/share/icons/hicolor/scalable/apps"
mkdir -p "${BUILD_ROOT}/usr/share/icons/hicolor/256x256/apps"
mkdir -p "${BUILD_ROOT}/usr/share/doc/rdp-shadow"
mkdir -p "${STABLE_DIR}"

echo "==> Copying package control and scripts..."
cp "${SCRIPT_DIR}/packaging/DEBIAN/control" "${BUILD_ROOT}/DEBIAN/"
cp "${SCRIPT_DIR}/packaging/DEBIAN/postinst" "${BUILD_ROOT}/DEBIAN/"
cp "${SCRIPT_DIR}/packaging/DEBIAN/prerm" "${BUILD_ROOT}/DEBIAN/"
chmod 755 "${BUILD_ROOT}/DEBIAN/postinst" "${BUILD_ROOT}/DEBIAN/prerm"

echo "==> Copying application payload..."
cp "${SCRIPT_DIR}/packaging/rdp-shadow.sh" "${BUILD_ROOT}/usr/bin/rdp-shadow"
chmod 755 "${BUILD_ROOT}/usr/bin/rdp-shadow"

cp -r "${SCRIPT_DIR}/src/"* "${BUILD_ROOT}/usr/share/rdp-shadow/"
cp "${SCRIPT_DIR}/packaging/rdp-shadow.desktop" "${BUILD_ROOT}/usr/share/applications/"

if [ -f "${SCRIPT_DIR}/src/resources/app.svg" ]; then
    cp "${SCRIPT_DIR}/src/resources/app.svg" "${BUILD_ROOT}/usr/share/icons/hicolor/scalable/apps/rdp-shadow.svg"
fi

if [ -f "${SCRIPT_DIR}/src/resources/app.png" ]; then
    cp "${SCRIPT_DIR}/src/resources/app.png" "${BUILD_ROOT}/usr/share/icons/hicolor/256x256/apps/rdp-shadow.png"
fi

if [ -f "${SCRIPT_DIR}/../../LICENSE" ]; then
    cp "${SCRIPT_DIR}/../../LICENSE" "${BUILD_ROOT}/usr/share/doc/rdp-shadow/copyright"
fi

echo "==> Setting permissions..."
find "${BUILD_ROOT}" -type d -exec chmod 755 {} +
find "${BUILD_ROOT}/usr/share/rdp-shadow" -type f -exec chmod 644 {} +
chmod 755 "${BUILD_ROOT}/usr/share/rdp-shadow/rdp_shadow.py"

echo "==> Compiling Debian package with dpkg-deb..."
dpkg-deb --build --root-owner-group "${BUILD_ROOT}" "${STABLE_DIR}/${DEB_NAME}"

echo "==> Cleaning up temporary build root..."
rm -rf "${BUILD_ROOT}"

echo "✓ Successfully built: ${STABLE_DIR}/${DEB_NAME}"
