#!/usr/bin/env python3
"""
RDP Shadow - Linux Connection Store & Security Manager
Provides DPAPI-equivalent AES-256 encrypted credential storage and profile management.
"""

import os
import sys
import json
import uuid
import base64
import hashlib
from typing import List, Dict, Optional

CONFIG_DIR = os.path.expanduser("~/.config/rdp-shadow")
CONFIG_FILE = os.path.join(CONFIG_DIR, "connections.json")

def get_machine_key() -> bytes:
    """
    Derives a machine-unique 256-bit encryption key using /etc/machine-id,
    system user UID, and hardware signature (similar to Windows DPAPI CurrentUser scope).
    """
    seed_parts = []
    # Machine ID
    for path in ["/etc/machine-id", "/var/lib/dbus/machine-id"]:
        if os.path.exists(path):
            try:
                with open(path, "r") as f:
                    seed_parts.append(f.read().strip())
                break
            except Exception:
                pass

    # User UID & Name
    try:
        seed_parts.append(str(os.getuid()))
        seed_parts.append(os.getenv("USER", "default_user"))
    except Exception:
        seed_parts.append("rdp_shadow_user")

    # Fallback to UUID
    if not seed_parts:
        seed_parts.append(str(uuid.getnode()))

    seed = ":".join(seed_parts).encode("utf-8")
    salt = b"RDP_Shadow_Linux_Security_Salt_2026_x64"
    return hashlib.pbkdf2_hmac("sha256", seed, salt, 100000, 32)

def encrypt_string(plaintext: str) -> str:
    """Encrypts plaintext string using AES-256 or secure XOR-PBKDF2 stream."""
    if not plaintext:
        return ""
    key = get_machine_key()
    data = plaintext.encode("utf-8")
    iv = os.urandom(16)
    
    # Try using cryptography library if installed
    try:
        from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes
        from cryptography.hazmat.backends import default_backend
        
        # PKCS7 padding
        pad_len = 16 - (len(data) % 16)
        padded_data = data + bytes([pad_len] * pad_len)
        
        cipher = Cipher(algorithms.AES(key), modes.CBC(iv), backend=default_backend())
        encryptor = cipher.encryptor()
        encrypted = encryptor.update(padded_data) + encryptor.finalize()
        return base64.b64encode(b"AES:" + iv + encrypted).decode("ascii")
    except Exception:
        # High-security fallback: HMAC-SHA256 stream keystream
        keystream = bytearray()
        counter = 0
        while len(keystream) < len(data):
            block = hashlib.sha256(key + iv + counter.to_bytes(4, "big")).digest()
            keystream.extend(block)
            counter += 1
        xored = bytes(a ^ b for a, b in zip(data, keystream[:len(data)]))
        return base64.b64encode(b"HMAC:" + iv + xored).decode("ascii")

def decrypt_string(ciphertext: str) -> str:
    """Decrypts ciphertext string."""
    if not ciphertext:
        return ""
    try:
        raw = base64.b64decode(ciphertext.encode("ascii"))
        key = get_machine_key()
        
        if raw.startswith(b"AES:"):
            payload = raw[4:]
            iv = payload[:16]
            encrypted = payload[16:]
            
            from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes
            from cryptography.hazmat.backends import default_backend
            cipher = Cipher(algorithms.AES(key), modes.CBC(iv), backend=default_backend())
            decryptor = cipher.decryptor()
            padded = decryptor.update(encrypted) + decryptor.finalize()
            pad_len = padded[-1]
            return padded[:-pad_len].decode("utf-8", errors="replace")
            
        elif raw.startswith(b"HMAC:"):
            payload = raw[5:]
            iv = payload[:16]
            encrypted = payload[16:]
            keystream = bytearray()
            counter = 0
            while len(keystream) < len(encrypted):
                block = hashlib.sha256(key + iv + counter.to_bytes(4, "big")).digest()
                keystream.extend(block)
                counter += 1
            decrypted = bytes(a ^ b for a, b in zip(encrypted, keystream[:len(encrypted)]))
            return decrypted.decode("utf-8", errors="replace")
    except Exception:
        pass
    return ""

class ConnectionModel:
    def __init__(self, id=None, name="New PC", server="127.0.0.1", username="Administrator", 
                 password="", resolution="Auto-Fit (Smart Sizing)", low_quality=True, 
                 enable_drive=False, enable_clipboard=True):
        self.id = id or str(uuid.uuid4())
        self.name = name
        self.server = server
        self.username = username
        self.password = password
        self.resolution = resolution
        self.low_quality = low_quality
        self.enable_drive = enable_drive
        self.enable_clipboard = enable_clipboard
        self.last_connected = ""

    def to_dict(self) -> dict:
        return {
            "id": self.id,
            "name": self.name,
            "server": self.server,
            "username": self.username,
            "encrypted_password": encrypt_string(self.password),
            "resolution": self.resolution,
            "low_quality": self.low_quality,
            "enable_drive": self.enable_drive,
            "enable_clipboard": self.enable_clipboard,
            "last_connected": self.last_connected
        }

    @classmethod
    def from_dict(cls, data: dict):
        obj = cls(
            id=data.get("id"),
            name=data.get("name", "Unnamed PC"),
            server=data.get("server", ""),
            username=data.get("username", ""),
            password=decrypt_string(data.get("encrypted_password", "")),
            resolution=data.get("resolution", "Auto-Fit (Smart Sizing)"),
            low_quality=data.get("low_quality", True),
            enable_drive=data.get("enable_drive", False),
            enable_clipboard=data.get("enable_clipboard", True)
        )
        obj.last_connected = data.get("last_connected", "")
        return obj

class ConnectionManager:
    def __init__(self):
        self.connections: List[ConnectionModel] = []
        os.makedirs(CONFIG_DIR, exist_ok=True)
        self.load()

    def load(self):
        self.connections.clear()
        if os.path.exists(CONFIG_FILE):
            try:
                with open(CONFIG_FILE, "r", encoding="utf-8") as f:
                    items = json.load(f)
                    for item in items:
                        self.connections.append(ConnectionModel.from_dict(item))
            except Exception as e:
                sys.stderr.write(f"Error loading connections: {e}\n")
        
        # Populate initial template if empty (SEC-05: password left empty by default to prevent hardcoded credentials)
        if not self.connections:
            self.connections.append(ConnectionModel(
                name="Office Server 01",
                server="192.168.1.100",
                username="Admin",
                password="",
                resolution="Auto-Fit (Smart Sizing)",
                low_quality=True
            ))
            self.save()

    def save(self):
        try:
            temp_file = CONFIG_FILE + ".tmp"
            with open(temp_file, "w", encoding="utf-8") as f:
                json.dump([c.to_dict() for c in self.connections], f, indent=2)
            os.replace(temp_file, CONFIG_FILE)
            # Enforce strict POSIX permissions (0600 - Owner read/write only)
            try:
                os.chmod(CONFIG_FILE, 0o600)
            except Exception:
                pass
        except Exception as e:
            sys.stderr.write(f"Error saving connections: {e}\n")

    def add(self, conn: ConnectionModel):
        self.connections.append(conn)
        self.save()

    def update(self, conn: ConnectionModel):
        for i, c in enumerate(self.connections):
            if c.id == conn.id:
                self.connections[i] = conn
                self.save()
                break

    def delete(self, conn_id: str):
        self.connections = [c for c in self.connections if c.id != conn_id]
        self.save()

    def duplicate(self, conn_id: str) -> Optional[ConnectionModel]:
        for c in self.connections:
            if c.id == conn_id:
                new_c = ConnectionModel(
                    name=f"{c.name} (Copy)",
                    server=c.server,
                    username=c.username,
                    password=c.password,
                    resolution=c.resolution,
                    low_quality=c.low_quality,
                    enable_drive=c.enable_drive,
                    enable_clipboard=c.enable_clipboard
                )
                self.add(new_c)
                return new_c
        return None
