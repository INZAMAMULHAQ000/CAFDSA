export function initResizer(sidebarSelector, resizerSelector, isLeft) {
    const sidebar = document.querySelector(sidebarSelector);
    const resizer = document.querySelector(resizerSelector);
    const container = document.querySelector('.cafm-container');

    if (!sidebar || !resizer || !container) return;

    let isResizing = false;

    resizer.addEventListener('mousedown', function (e) {
        isResizing = true;
        document.body.style.cursor = 'col-resize';
        resizer.classList.add('dragging');
        
        // Prevent text selection during drag
        document.body.style.userSelect = 'none';
    });

    document.addEventListener('mousemove', function (e) {
        if (!isResizing) return;

        let newWidth;
        if (isLeft) {
            newWidth = e.clientX;
        } else {
            newWidth = window.innerWidth - e.clientX;
        }

        // Constraints
        const minWidth = 100;
        const maxWidth = 600;

        if (newWidth >= minWidth && newWidth <= maxWidth) {
            sidebar.style.width = newWidth + 'px';
        }
    });

    document.addEventListener('mouseup', function (e) {
        if (isResizing) {
            isResizing = false;
            document.body.style.cursor = 'default';
            resizer.classList.remove('dragging');
            document.body.style.userSelect = '';
            
            // Save preference
            localStorage.setItem(sidebarSelector + '-width', sidebar.style.width);
        }
    });

    // Load saved width
    const savedWidth = localStorage.getItem(sidebarSelector + '-width');
    if (savedWidth) {
        sidebar.style.width = savedWidth;
    }
}
