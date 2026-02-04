window.smartGrid = {
    setupResizers: function (tableId) {
        const table = document.getElementById(tableId);
        if (!table) return;

        // Load saved widths
        const savedWidths = localStorage.getItem('grid_widths_' + tableId);
        if (savedWidths) {
            const widths = JSON.parse(savedWidths);
            const ths = table.querySelectorAll('th');
            ths.forEach((th, index) => {
                if (widths[index]) th.style.width = widths[index];
            });
        }

        const cols = table.querySelectorAll('th');
        cols.forEach(col => {
            const resizer = col.querySelector('.column-resizer');
            if (!resizer) return;

            let x = 0;
            let w = 0;

            const mouseDownHandler = function (e) {
                // Prevent text selection during resize
                document.body.style.userSelect = 'none';
                x = e.clientX;
                const styles = window.getComputedStyle(col);
                w = parseInt(styles.width, 10);

                document.addEventListener('mousemove', mouseMoveHandler);
                document.addEventListener('mouseup', mouseUpHandler);
                resizer.classList.add('resizing');
            };

            const mouseMoveHandler = function (e) {
                const dx = e.clientX - x;
                const newWidth = Math.max(50, w + dx);
                col.style.width = `${newWidth}px`;
            };

            const mouseUpHandler = function () {
                document.body.style.userSelect = '';
                document.removeEventListener('mousemove', mouseMoveHandler);
                document.removeEventListener('mouseup', mouseUpHandler);
                resizer.classList.remove('resizing');

                // Save width to local storage
                const widths = {};
                table.querySelectorAll('th').forEach((th, index) => {
                    widths[index] = th.style.width;
                });
                localStorage.setItem('grid_widths_' + tableId, JSON.stringify(widths));
            };

            resizer.addEventListener('mousedown', mouseDownHandler);
        });
    }
};
