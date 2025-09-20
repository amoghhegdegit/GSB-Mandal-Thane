// Dashboard Charts JavaScript
let bookingChart = null;
let serviceChart = null;

window.initializeCharts = (bookingData, serviceData) => {
    // Initialize booking trends chart
    const bookingCtx = document.getElementById('bookingChart');
    if (bookingCtx) {
        if (bookingChart) {
            bookingChart.destroy();
        }
        
        bookingChart = new Chart(bookingCtx, {
            type: 'line',
            data: bookingData,
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        display: false
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        grid: {
                            color: 'rgba(0,0,0,0.1)'
                        }
                    },
                    x: {
                        grid: {
                            color: 'rgba(0,0,0,0.1)'
                        }
                    }
                },
                elements: {
                    point: {
                        radius: 6,
                        hoverRadius: 8
                    }
                }
            }
        });
    }
    
    // Initialize service distribution chart
    const serviceCtx = document.getElementById('serviceChart');
    if (serviceCtx) {
        if (serviceChart) {
            serviceChart.destroy();
        }
        
        serviceChart = new Chart(serviceCtx, {
            type: 'doughnut',
            data: serviceData,
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: {
                            padding: 20,
                            usePointStyle: true
                        }
                    }
                },
                cutout: '60%'
            }
        });
    }
};

// Notification system
window.notificationSystem = {
    connection: null,
    
    async initialize(accessToken) {
        try {
            this.connection = new signalR.HubConnectionBuilder()
                .withUrl("/notificationHub", {
                    accessTokenFactory: () => accessToken
                })
                .withAutomaticReconnect()
                .build();
            
            this.connection.on("ReceiveNotification", (notification) => {
                this.showNotification(notification);
            });
            
            await this.connection.start();
            console.log("SignalR Connected");
        } catch (err) {
            console.error("SignalR Connection Error: ", err);
        }
    },
    
    showNotification(notification) {
        // Create notification element
        const notificationContainer = document.getElementById('notification-container') || this.createNotificationContainer();
        
        const notificationElement = document.createElement('div');
        notificationElement.className = `notification notification-${notification.Type} animate__animated animate__slideInRight`;
        notificationElement.innerHTML = `
            <div class="notification-content">
                <div class="notification-header">
                    <strong>${notification.Title}</strong>
                    <button class="notification-close" onclick="this.parentElement.parentElement.parentElement.remove()">×</button>
                </div>
                <div class="notification-message">${notification.Message}</div>
                <div class="notification-time">${new Date(notification.Timestamp).toLocaleTimeString()}</div>
            </div>
        `;
        
        notificationContainer.appendChild(notificationElement);
        
        // Auto remove after 5 seconds
        setTimeout(() => {
            if (notificationElement.parentNode) {
                notificationElement.classList.add('animate__slideOutRight');
                setTimeout(() => {
                    if (notificationElement.parentNode) {
                        notificationElement.remove();
                    }
                }, 500);
            }
        }, 5000);
    },
    
    createNotificationContainer() {
        const container = document.createElement('div');
        container.id = 'notification-container';
        container.className = 'notification-container';
        document.body.appendChild(container);
        return container;
    }
};

// Dark mode toggle
window.darkModeToggle = {
    toggle() {
        const body = document.body;
        const isDark = body.classList.contains('dark-mode');
        
        if (isDark) {
            body.classList.remove('dark-mode');
            localStorage.setItem('darkMode', 'false');
        } else {
            body.classList.add('dark-mode');
            localStorage.setItem('darkMode', 'true');
        }
        
        // Update charts if they exist
        if (bookingChart || serviceChart) {
            this.updateChartsTheme(!isDark);
        }
    },
    
    initialize() {
        const savedMode = localStorage.getItem('darkMode');
        if (savedMode === 'true') {
            document.body.classList.add('dark-mode');
        }
    },
    
    updateChartsTheme(isDark) {
        const textColor = isDark ? '#ffffff' : '#666666';
        const gridColor = isDark ? 'rgba(255,255,255,0.1)' : 'rgba(0,0,0,0.1)';
        
        if (bookingChart) {
            bookingChart.options.scales.y.grid.color = gridColor;
            bookingChart.options.scales.x.grid.color = gridColor;
            bookingChart.options.scales.y.ticks.color = textColor;
            bookingChart.options.scales.x.ticks.color = textColor;
            bookingChart.update();
        }
        
        if (serviceChart) {
            serviceChart.options.plugins.legend.labels.color = textColor;
            serviceChart.update();
        }
    }
};

// Initialize dark mode on page load
document.addEventListener('DOMContentLoaded', () => {
    window.darkModeToggle.initialize();
});