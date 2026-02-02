export function initResizer(sidebarSelector, resizerSelector, isLeft, containerSelector) {
    if(!document.querySelector(sidebarSelector)) return;
    
    // ... (rest of the resizer code is fine, but I'll paste the whole file back to be safe or append)
    // Actually, I should use replace_file_content or multi_replace if I can, but write_to_file overwrites. 
    // I will rewrite the whole file with my additions.
    
    // ... [Previous Resizer Code] ...
    console.log(`[Resizer] Initializing for ${sidebarSelector} with handle ${resizerSelector}`);

    const sidebar = document.querySelector(sidebarSelector);
    const resizer = document.querySelector(resizerSelector);
    const container = containerSelector ? document.querySelector(containerSelector) : (sidebar ? sidebar.parentElement : null);

    if (!sidebar || !resizer) {
        console.warn(`[Resizer] Could not find elements: sidebar=${!!sidebar}, resizer=${!!resizer}`);
        return;
    }

    let isResizing = false;

    function startResizing(e) {
        console.log(`[Resizer] Mousedown on ${resizerSelector}`);
        isResizing = true;
        document.body.classList.add('is-resizing');
        resizer.classList.add('dragging');

        document.body.style.userSelect = 'none';
        document.body.style.cursor = 'col-resize';

        window.addEventListener('mousemove', handleMouseMove);
        window.addEventListener('mouseup', stopResizing);

        e.preventDefault();
    }

    function handleMouseMove(e) {
        if (!isResizing) return;

        let newWidth;
        const rect = container ? container.getBoundingClientRect() : { left: 0, right: window.innerWidth };

        if (isLeft) {
            newWidth = e.clientX - rect.left;
        } else {
            newWidth = rect.right - e.clientX;
        }

        // Constraints
        const minWidth = 100;
        const maxWidth = 800;

        if (newWidth >= minWidth && newWidth <= maxWidth) {
            const widthStr = `${newWidth}px`;
            sidebar.style.width = widthStr;
            sidebar.style.flexBasis = widthStr;
            sidebar.style.minWidth = widthStr;
            sidebar.style.maxWidth = widthStr;
        }
    }

    function stopResizing() {
        if (isResizing) {
            console.log(`[Resizer] Mouseup. Final width for ${sidebarSelector}: ${sidebar.style.width}`);
            isResizing = false;
            document.body.classList.remove('is-resizing');
            resizer.classList.remove('dragging');
            document.body.style.userSelect = '';
            document.body.style.cursor = '';

            window.removeEventListener('mousemove', handleMouseMove);
            window.removeEventListener('mouseup', stopResizing);

            localStorage.setItem(sidebarSelector + '-width', sidebar.style.width);
        }
    }

    resizer.addEventListener('mousedown', startResizing);

    // Load saved width
    const savedWidth = localStorage.getItem(sidebarSelector + '-width');
    if (savedWidth) {
        console.log(`[Resizer] Loading saved width for ${sidebarSelector}: ${savedWidth}`);
        sidebar.style.width = savedWidth;
        sidebar.style.flexBasis = savedWidth;
        sidebar.style.minWidth = savedWidth;
        sidebar.style.maxWidth = savedWidth;
    }
}

export function setTheme(theme) {
    document.documentElement.setAttribute('data-theme', theme);
    localStorage.setItem('theme', theme);
}

export function getTheme() {
    return localStorage.getItem('theme') || 'light';
}

export function initTheme() {
    const theme = getTheme();
    setTheme(theme);
}
