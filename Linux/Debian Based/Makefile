# ==============================================================================
# RDP Shadow - GNU Makefile (Debian-Based Linux Edition)
# ==============================================================================

SHELL := /bin/bash
PREFIX ?= /usr
DESTDIR ?=

.PHONY: all deb portable install uninstall clean

all: deb portable

deb:
	@echo "Building Debian (.deb) package..."
	@python3 build_deb.py || ./build_deb.sh

portable:
	@echo "Building Portable Linux distribution..."
	@python3 build_portable.py

install:
	@echo "Installing RDP Shadow to $(DESTDIR)$(PREFIX)..."
	install -d $(DESTDIR)$(PREFIX)/bin
	install -d $(DESTDIR)$(PREFIX)/share/rdp-shadow
	install -d $(DESTDIR)$(PREFIX)/share/applications
	install -d $(DESTDIR)$(PREFIX)/share/icons/hicolor/scalable/apps
	install -d $(DESTDIR)$(PREFIX)/share/icons/hicolor/256x256/apps
	
	install -m 755 packaging/rdp-shadow.sh $(DESTDIR)$(PREFIX)/bin/rdp-shadow
	cp -r src/* $(DESTDIR)$(PREFIX)/share/rdp-shadow/
	install -m 644 packaging/rdp-shadow.desktop $(DESTDIR)$(PREFIX)/share/applications/
	install -m 644 src/resources/app.svg $(DESTDIR)$(PREFIX)/share/icons/hicolor/scalable/apps/rdp-shadow.svg
	install -m 644 src/resources/app.png $(DESTDIR)$(PREFIX)/share/icons/hicolor/256x256/apps/rdp-shadow.png
	
	@if [ -x $$(which update-desktop-database 2>/dev/null) ]; then update-desktop-database -q $(DESTDIR)$(PREFIX)/share/applications; fi
	@if [ -x $$(which gtk-update-icon-cache 2>/dev/null) ]; then gtk-update-icon-cache -q -t -f $(DESTDIR)$(PREFIX)/share/icons/hicolor; fi
	@echo "Installation complete. Run 'rdp-shadow' to start."

uninstall:
	@echo "Uninstalling RDP Shadow..."
	rm -f $(DESTDIR)$(PREFIX)/bin/rdp-shadow
	rm -rf $(DESTDIR)$(PREFIX)/share/rdp-shadow
	rm -f $(DESTDIR)$(PREFIX)/share/applications/rdp-shadow.desktop
	rm -f $(DESTDIR)$(PREFIX)/share/icons/hicolor/scalable/apps/rdp-shadow.svg
	rm -f $(DESTDIR)$(PREFIX)/share/icons/hicolor/256x256/apps/rdp-shadow.png
	@echo "Uninstallation complete."

clean:
	@echo "Cleaning build artifacts..."
	rm -rf /tmp/rdp-shadow-deb-build
