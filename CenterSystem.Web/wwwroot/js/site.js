/* ==========================================================================
   CENTER SYSTEM — ENTERPRISE ERP / SAAS CLIENT ENGINE (RTL)
   ========================================================================== */

// ==========================================
// 0. EARLY THEME HYDRATION (PREVENTS FOUC)
// ==========================================
(function () {
    try {
        const savedTheme = localStorage.getItem('cs-theme') || 'dark';
        document.documentElement.setAttribute('data-theme', savedTheme);
        document.documentElement.setAttribute('data-bs-theme', savedTheme);
    } catch (e) { }
})();

// ==========================================
// 1. THEME MANAGEMENT SYSTEM
// ==========================================
const ThemeManager = {
    THEME_KEY: 'cs-theme',

    init: function () {
        const savedTheme = localStorage.getItem(this.THEME_KEY) || 'dark';
        this.applyTheme(savedTheme, false);

        const toggleBtn = document.getElementById('themeToggleBtn');
        if (toggleBtn && !toggleBtn.dataset.themeBound) {
            toggleBtn.dataset.themeBound = 'true';
            toggleBtn.addEventListener('click', () => {
                const current = document.documentElement.getAttribute('data-theme') || 'dark';
                const newTheme = current === 'dark' ? 'light' : 'dark';
                this.applyTheme(newTheme, true);
                try {
                    localStorage.setItem(this.THEME_KEY, newTheme);
                } catch (e) { }
            });
        }
    },

    applyTheme: function (theme, updateCharts = true) {
        document.documentElement.setAttribute('data-theme', theme);
        document.documentElement.setAttribute('data-bs-theme', theme);

        const icon = document.getElementById('themeToggleIcon');
        if (icon) {
            icon.className = theme === 'dark' ? 'fas fa-moon' : 'fas fa-sun';
        }

        const toggleBtn = document.getElementById('themeToggleBtn');
        if (toggleBtn) {
            const isDark = theme === 'dark';
            toggleBtn.setAttribute('aria-label', isDark ? 'تبديل إلى الوضع النهاري' : 'تبديل إلى الوضع الليلي');
            toggleBtn.setAttribute('title', isDark ? 'التبديل للوضع النهاري' : 'التبديل للوضع الليلي');
        }

        // Safely notify Charts to adapt colors without recreating polling timers
        if (updateCharts && window.Chart && typeof window.updateChartsTheme === 'function') {
            window.updateChartsTheme(theme);
        }
    }
};

// ==========================================
// 2. SIDEBAR BEHAVIOR & DYNAMIC ACTIVE STATE
// ==========================================
const SidebarManager = {
    initialized: false,

    init: function () {
        if (this.initialized) {
            this.applyActiveState();
            return;
        }
        this.initialized = true;

        // Toggle sub-menus via event delegation
        document.addEventListener('click', (e) => {
            const subToggle = e.target.closest('.has-sub');
            if (subToggle) {
                e.preventDefault();
                const parent = subToggle.parentElement;
                if (parent) {
                    const isOpen = parent.classList.toggle('open');
                    subToggle.setAttribute('aria-expanded', isOpen ? 'true' : 'false');
                }
            }
        });

        // Mobile Sidebar Drawer Toggle & Backdrop
        const toggleBtn = document.getElementById('sidebarToggle');
        const sidebar = document.getElementById('sidebar');
        const backdrop = document.getElementById('sidebarBackdrop');

        const closeSidebar = () => {
            if (sidebar) sidebar.classList.remove('show');
            if (backdrop) backdrop.classList.remove('show');
            document.body.classList.remove('sidebar-open');
            if (toggleBtn) toggleBtn.setAttribute('aria-expanded', 'false');
        };

        const openSidebar = () => {
            if (sidebar) sidebar.classList.add('show');
            if (backdrop) backdrop.classList.add('show');
            document.body.classList.add('sidebar-open');
            if (toggleBtn) toggleBtn.setAttribute('aria-expanded', 'true');
        };

        if (toggleBtn && sidebar && backdrop) {
            toggleBtn.addEventListener('click', () => {
                const isOpen = sidebar.classList.contains('show');
                if (isOpen) {
                    closeSidebar();
                } else {
                    openSidebar();
                }
            });

            backdrop.addEventListener('click', closeSidebar);

            // Close on Escape key
            document.addEventListener('keydown', (e) => {
                if (e.key === 'Escape' && sidebar.classList.contains('show')) {
                    closeSidebar();
                }
            });

            // Close mobile sidebar when clicking a direct navigation link on mobile
            sidebar.querySelectorAll('a:not(.has-sub)').forEach(link => {
                link.addEventListener('click', () => {
                    if (window.innerWidth <= 1024) {
                        closeSidebar();
                    }
                });
            });
        }

        this.applyActiveState();
    },

    applyActiveState: function () {
        const currentPath = window.location.pathname.toLowerCase();
        const navLinks = document.querySelectorAll('.sidebar .nav-link, .sidebar .sub-menu a');

        // Reset previous active classes
        navLinks.forEach(link => link.classList.remove('active'));
        document.querySelectorAll('.sidebar .menu-item').forEach(item => item.classList.remove('open'));

        // Handle Root & Dashboard routes
        if (currentPath === '' || currentPath === '/' || currentPath === '/dashboard' || currentPath === '/dashboard/index') {
            const dashLink = document.querySelector('.sidebar a[href*="Dashboard"]') || document.querySelector('.sidebar a[href="/"]');
            if (dashLink) dashLink.classList.add('active');
            return;
        }

        let matchedLink = null;
        let longestMatchLength = 0;

        // 1. Direct and prefix matching
        navLinks.forEach(link => {
            const href = link.getAttribute('href');
            if (!href || href === '#') return;

            const targetPath = href.toLowerCase();
            if (currentPath === targetPath) {
                longestMatchLength = targetPath.length + 1000; // Exact match priority
                matchedLink = link;
            } else if (targetPath !== '/' && currentPath.startsWith(targetPath)) {
                if (targetPath.length > longestMatchLength) {
                    longestMatchLength = targetPath.length;
                    matchedLink = link;
                }
            }
        });

        // 2. Controller-level matching fallback
        if (!matchedLink) {
            const pathParts = currentPath.split('/').filter(Boolean);
            const controllerSegment = pathParts[0] ? pathParts[0].toLowerCase() : '';

            if (controllerSegment) {
                const searchRoot = controllerSegment.endsWith('s') ? controllerSegment.slice(0, -1) : controllerSegment;

                navLinks.forEach(link => {
                    const href = link.getAttribute('href');
                    if (!href || href === '#') return;
                    const hLower = href.toLowerCase();
                    if (hLower.includes('/' + controllerSegment) || (searchRoot.length > 3 && hLower.includes('/' + searchRoot))) {
                        if (!matchedLink || (hLower.includes('index') && !currentPath.includes('create'))) {
                            matchedLink = link;
                        }
                    }
                });
            }
        }

        // Apply active visual states
        if (matchedLink) {
            matchedLink.classList.add('active');

            // If the matched link is inside a sub-menu:
            const parentSub = matchedLink.closest('.sub-menu');
            if (parentSub) {
                const menuItem = parentSub.closest('.menu-item');
                if (menuItem) {
                    menuItem.classList.add('open');
                    const parentLink = menuItem.querySelector('.has-sub');
                    if (parentLink) {
                        parentLink.classList.add('active');
                        parentLink.setAttribute('aria-expanded', 'true');
                    }
                }
            }
        }
    }
};

// ==========================================
// 3. REUSABLE LIVE SEARCH & AJAX PAGINATION
// ==========================================
function initializeLiveSearch(searchBoxSelector, tableContainerSelector, searchUrl) {
    let timeout = null;

    $(document).on('keyup', searchBoxSelector, function () {
        clearTimeout(timeout);
        timeout = setTimeout(() => {
            loadData(1);
        }, 350);
    });

    $(document).on('click', tableContainerSelector + ' .page-btn, .page-btn', function (e) {
        e.preventDefault();
        const page = $(this).data('page');
        if (page) {
            loadData(page);
        }
    });

    function loadData(page) {
        const searchValue = $(searchBoxSelector).val();
        $.ajax({
            url: searchUrl,
            data: { search: searchValue, page: page },
            success: function (result) {
                $(tableContainerSelector).html(result);
            }
        });
    }
}

// ==========================================
// 4. GLOBAL ARABIC DATATABLES DEFAULTS
// ==========================================
function initDataTableDefaults() {
    if (typeof $ !== 'undefined' && $.fn && $.fn.dataTable) {
        $.extend(true, $.fn.dataTable.defaults, {
            language: {
                search: '🔍 بحث:',
                lengthMenu: 'عرض _MENU_ عنصر',
                info: 'عرض _START_ إلى _END_ من _TOTAL_ عنصر',
                infoEmpty: 'عرض 0 إلى 0 من 0 عنصر',
                infoFiltered: '(تمت التصفية من _MAX_ إجمالي عنصر)',
                zeroRecords: 'لم يتم العثور على سجلات مطابقة',
                paginate: {
                    first: 'الأول',
                    last: 'الأخير',
                    next: 'التالي',
                    previous: 'السابق'
                }
            }
        });
    }
}

// ==========================================
// 5. EXTRACTED GROUP & ATTENDANCE LOGIC
// ==========================================
function initGroupStudentSelector() {
    const filterInput = document.getElementById('studentFilterInput');
    if (filterInput) {
        filterInput.addEventListener('input', function () {
            const q = this.value.toLowerCase().trim();
            document.querySelectorAll('#studentsTableBody .student-row').forEach(row => {
                const name = (row.dataset.name || '').toLowerCase();
                const phone = (row.dataset.phone || '').toLowerCase();
                const matches = name.includes(q) || phone.includes(q);
                row.classList.toggle('is-hidden', !matches);
            });
        });
    }

    const selectAll = document.getElementById('selectAllStudents');
    if (selectAll) {
        selectAll.addEventListener('change', function () {
            document.querySelectorAll('.student-checkbox').forEach(cb => {
                cb.checked = selectAll.checked;
            });
            updateGroupSelectedCount();
        });
    }

    function updateGroupSelectedCount() {
        const count = document.querySelectorAll('.student-checkbox:checked').length;
        const countEl = document.getElementById('selectedCount');
        if (countEl) {
            countEl.textContent = count + ' طالب مُختار';
        }
    }

    document.querySelectorAll('.student-checkbox').forEach(cb => {
        cb.addEventListener('change', updateGroupSelectedCount);
    });
}

function updateAttendanceProgress() {
    const total = $('.student-row').length;
    const checked = $('.student-check-hidden:checked').length;
    const percentage = total > 0 ? Math.round((checked / total) * 100) : 0;

    const presentBar = document.getElementById('presentProgress');
    if (presentBar) {
        presentBar.style.setProperty('--progress-width', percentage + '%');
        presentBar.classList.add('progress-dynamic');
        presentBar.setAttribute('aria-valuenow', percentage);
    }
    $('#presentPercentageText').text(percentage + '%');
    $('#presentCountText').text(checked);
}

function loadReport() {
    const groupId = $("#groupId").val() || $("#SelectedGroupId").val();
    const startDate = $("#fromDate").val() || $("#StartDate").val();
    const endDate = $("#toDate").val() || $("#EndDate").val();

    if (!groupId) {
        alert("من فضلك اختر المجموعة.");
        return;
    }

    const container = $("#reportContainer").length ? $("#reportContainer") : $("#reportResult");
    if (container.length) {
        container.html('<div class="text-center py-5"><div class="spinner-border text-primary" role="status"></div><p class="mt-2 text-muted">جاري تحميل التقرير...</p></div>');
    }

    $.ajax({
        url: "/Attendance/ReportResult",
        type: "GET",
        data: {
            groupId: groupId,
            startDate: startDate,
            endDate: endDate
        },
        success: function (result) {
            container.html(result);
            if (typeof initAttendanceReportChart === 'function') {
                initAttendanceReportChart();
            }
        },
        error: function () {
            container.html(
                '<div class="alert alert-danger">' +
                'حدث خطأ أثناء تحميل التقرير.' +
                '</div>'
            );
        }
    });
}


// ==========================================
// 6. DASHBOARD CHARTS & REAL-TIME UPDATES
// ==========================================
let activeDashboardRevenueChart = null;
let activeDashboardAttendanceChart = null;
let activeAttendanceReportChart = null;
let activeAdminStudentsChart = null;
let dashboardPollingInterval = null;
let latestDashboardData = null;
let latestAttendanceReportData = null;

function getChartColors() {
    const isDark = (document.documentElement.getAttribute('data-theme') || 'dark') === 'dark';
    return {
        textColor: isDark ? '#94a3b8' : '#64748b',
        gridColor: isDark ? 'rgba(255, 255, 255, 0.05)' : 'rgba(0, 0, 0, 0.05)',
        primary: '#2563eb',
        primaryFill: isDark ? 'rgba(37, 99, 235, 0.25)' : 'rgba(37, 99, 235, 0.15)',
        success: '#10b981',
        successFill: isDark ? 'rgba(16, 185, 129, 0.25)' : 'rgba(16, 185, 129, 0.15)',
        purple: '#8b5cf6',
        purpleFill: isDark ? 'rgba(139, 92, 246, 0.25)' : 'rgba(139, 92, 246, 0.15)'
    };
}

function renderDashboardCharts(data) {
    if (!data || !data.revenueChart || !data.attendanceChart) return;
    const revCtx = document.getElementById('revenueChart');
    const attCtx = document.getElementById('attendanceChart');
    if (!revCtx || !attCtx || !window.Chart) return;

    const colors = getChartColors();
    const revenueLabels = data.revenueChart.map(x => x.label);
    const revenueValues = data.revenueChart.map(x => x.value);
    const attendanceLabels = data.attendanceChart.map(x => x.label);
    const attendanceValues = data.attendanceChart.map(x => x.value);

    // Safely destroy existing charts before recreating
    if (activeDashboardRevenueChart) {
        activeDashboardRevenueChart.destroy();
        activeDashboardRevenueChart = null;
    }
    if (typeof Chart.getChart === 'function') {
        const existingRev = Chart.getChart(revCtx);
        if (existingRev) existingRev.destroy();
    }

    if (activeDashboardAttendanceChart) {
        activeDashboardAttendanceChart.destroy();
        activeDashboardAttendanceChart = null;
    }
    if (typeof Chart.getChart === 'function') {
        const existingAtt = Chart.getChart(attCtx);
        if (existingAtt) existingAtt.destroy();
    }

    activeDashboardRevenueChart = new Chart(revCtx, {
        type: 'line',
        data: {
            labels: revenueLabels,
            datasets: [{
                label: 'الإيرادات',
                data: revenueValues,
                borderColor: colors.primary,
                backgroundColor: colors.primaryFill,
                fill: true,
                tension: 0.35,
                borderWidth: 2.5,
                pointBackgroundColor: colors.primary,
                pointRadius: 4
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { labels: { color: colors.textColor, font: { family: 'Cairo' } } }
            },
            scales: {
                x: {
                    grid: { color: colors.gridColor },
                    ticks: { color: colors.textColor, font: { family: 'Cairo' } }
                },
                y: {
                    grid: { color: colors.gridColor },
                    ticks: { color: colors.textColor, font: { family: 'Cairo' } }
                }
            }
        }
    });

    activeDashboardAttendanceChart = new Chart(attCtx, {
        type: 'bar',
        data: {
            labels: attendanceLabels,
            datasets: [{
                label: 'الحضور',
                data: attendanceValues,
                backgroundColor: colors.success,
                borderRadius: 8
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { labels: { color: colors.textColor, font: { family: 'Cairo' } } }
            },
            scales: {
                x: {
                    grid: { display: false },
                    ticks: { color: colors.textColor, font: { family: 'Cairo' } }
                },
                y: {
                    grid: { color: colors.gridColor },
                    ticks: { color: colors.textColor, font: { family: 'Cairo' } }
                }
            }
        }
    });
}

function initDashboardCharts() {
    const revCtx = document.getElementById('revenueChart');
    const attCtx = document.getElementById('attendanceChart');
    if (!revCtx || !attCtx || !window.Chart) return;

    if (!latestDashboardData) {
        const dataAttr = revCtx.getAttribute('data-dashboard-data') ||
            attCtx.getAttribute('data-dashboard-data') ||
            $('#dashboardChartsContainer').attr('data-dashboard-data');
        if (dataAttr) {
            try {
                latestDashboardData = JSON.parse(dataAttr);
            } catch (e) {
                console.error('Failed to parse initial dashboard data', e);
            }
        }
    }

    if (latestDashboardData) {
        renderDashboardCharts(latestDashboardData);
    }

    // Only ONE dashboard polling interval may exist
    if (!dashboardPollingInterval) {
        dashboardPollingInterval = setInterval(() => {
            // If the canvas no longer exists (page navigated away), clear interval
            if (!document.getElementById('revenueChart') && !document.getElementById('attendanceChart')) {
                clearInterval(dashboardPollingInterval);
                dashboardPollingInterval = null;
                return;
            }

            $.get('/Dashboard/GetData', function (data) {
                if (!data) return;
                latestDashboardData = data;
                $('.kpi-primary .kpi-value, .bg-dark h3').html(data.totalRevenue + ' <small>جنيه</small>');
                $('.kpi-success .kpi-value, .bg-success h3').html(data.totalPaid + ' <small>جنيه</small>');
                $('.kpi-danger .kpi-value, .bg-danger h3').html(data.totalRemaining + ' <small>جنيه</small>');
                if (data.studentsCount !== undefined) {
                    $('.kpi-info .kpi-value').html(data.studentsCount + ' <small>طالب</small>');
                }
                renderDashboardCharts(data);
            }).fail(function (err) {
                console.warn('Dashboard polling failed:', err);
            });
        }, 5000);
    }
}

function initAttendanceReportChart(providedData) {
    const chartCanvas = document.getElementById('attendanceReportChart');
    if (!chartCanvas || !window.Chart) return;

    let reportData = providedData || latestAttendanceReportData;
    if (!reportData) {
        const rawData = chartCanvas.getAttribute('data-report-data');
        if (!rawData) return;
        try {
            reportData = JSON.parse(rawData);
        } catch (e) {
            console.error('Failed to parse report data', e);
            return;
        }
    }

    if (!reportData || reportData.length === 0) return;
    latestAttendanceReportData = reportData;

    if (activeAttendanceReportChart) {
        activeAttendanceReportChart.destroy();
        activeAttendanceReportChart = null;
    }
    if (typeof Chart.getChart === 'function') {
        const existingRep = Chart.getChart(chartCanvas);
        if (existingRep) existingRep.destroy();
    }

    const colors = getChartColors();
    const ctx = chartCanvas.getContext('2d');
    const labels = reportData.map(x => x.studentName);
    const percentages = reportData.map(x => x.attendancePercentage);

    activeAttendanceReportChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'نسبة الحضور (%)',
                data: percentages,
                backgroundColor: colors.purple,
                borderRadius: 8,
                barThickness: 24,
                maxBarThickness: 32
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { display: false },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            return 'نسبة الحضور: ' + Number(context.raw).toFixed(1) + '%';
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    max: 100,
                    grid: { color: colors.gridColor },
                    ticks: {
                        color: colors.textColor,
                        callback: function (val) { return val + '%'; },
                        font: { family: 'Cairo' }
                    }
                },
                x: {
                    grid: { display: false },
                    ticks: {
                        color: colors.textColor,
                        autoSkip: false,
                        maxRotation: 45,
                        minRotation: 45,
                        font: { family: 'Cairo' }
                    }
                }
            }
        }
    });
}

function initAdminStudentsChart() {
    const ctx = document.getElementById('studentsChart');
    if (!ctx || !window.Chart) return;

    let labels = [];
    let data = [];
    try {
        labels = JSON.parse(ctx.getAttribute('data-grades') || '[]');
        data = JSON.parse(ctx.getAttribute('data-counts') || '[]');
    } catch (e) {
        console.error('Failed to parse admin students chart data', e);
        return;
    }

    if (activeAdminStudentsChart) {
        activeAdminStudentsChart.destroy();
        activeAdminStudentsChart = null;
    }
    if (typeof Chart.getChart === 'function') {
        const existing = Chart.getChart(ctx);
        if (existing) existing.destroy();
    }

    const colors = getChartColors();
    activeAdminStudentsChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'عدد الطلاب',
                data: data,
                backgroundColor: colors.primary,
                borderRadius: 8
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { labels: { color: colors.textColor, font: { family: 'Cairo' } } }
            },
            scales: {
                x: {
                    grid: { display: false },
                    ticks: { color: colors.textColor, font: { family: 'Cairo' } }
                },
                y: {
                    beginAtZero: true,
                    grid: { color: colors.gridColor },
                    ticks: { color: colors.textColor, font: { family: 'Cairo' } }
                }
            }
        }
    });
}

// Global Chart Theme Hook (safely updates active canvases without duplicate intervals)
window.updateChartsTheme = function () {
    if (!window.Chart) return;

    if (document.getElementById('revenueChart') && document.getElementById('attendanceChart')) {
        if (latestDashboardData) {
            renderDashboardCharts(latestDashboardData);
        } else {
            initDashboardCharts();
        }
    }

    if (document.getElementById('attendanceReportChart')) {
        initAttendanceReportChart();
    }

    if (document.getElementById('studentsChart')) {
        initAdminStudentsChart();
    }
};

// ==========================================
// 7. INITIALIZE EVERYTHING ON DOM READY
// ==========================================
function initializeCenterSystem() {
    // 1. Initialize Theme & sync state
    ThemeManager.init();

    // 2. Initialize Sidebar & Dynamic Active routes
    SidebarManager.init();

    // 3. Initialize DataTables Defaults
    initDataTableDefaults();

    // 4. Initialize Group Student Selector logic
    initGroupStudentSelector();

    // 5. Live Search auto-binding for data-live-search
    $('[data-live-search]').each(function () {
        const targetContainer = $(this).data('live-search');
        const searchUrl = $(this).data('search-url');
        const selector = '#' + $(this).attr('id');
        initializeLiveSearch(selector, targetContainer, searchUrl);
    });

    // 6. DataTables auto initialization
    if ($('#paymentTable').length && $.fn && $.fn.dataTable) {
        $('#paymentTable').DataTable();
    }

    // 7. Delete confirmation modal triggers
    const deleteBtn = document.getElementById('deleteBtn');
    if (deleteBtn) {
        deleteBtn.addEventListener('click', function (e) {
            e.preventDefault();
            const modalEl = document.getElementById('confirmModal');
            if (modalEl) {
                const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
                modal.show();
            }
        });
    }

    const confirmDeleteBtn = document.getElementById('confirmDeleteBtn');
    if (confirmDeleteBtn) {
        confirmDeleteBtn.addEventListener('click', function () {
            const deleteForm = document.getElementById('deleteForm');
            if (deleteForm) {
                const btn = document.getElementById('deleteBtn');
                if (btn) {
                    btn.classList.add('shake-animation');
                }
                setTimeout(() => {
                    deleteForm.submit();
                }, 400);
            }
        });
    }

    // 8. Attendance taking live updates
    if ($('.student-row').length && $('.student-check-hidden').length) {
        updateAttendanceProgress();

        $(document).on('change', '.student-check-hidden', function () {
            updateAttendanceProgress();
        });

        $(document).on('click', '#checkAll', function () {
            $('.student-check-hidden').prop('checked', true);
            updateAttendanceProgress();
        });

        $(document).on('click', '#uncheckAll', function () {
            $('.student-check-hidden').prop('checked', false);
            updateAttendanceProgress();
        });

        $(document).on('keyup', '#studentSearchInput', function () {
            const searchValue = $(this).val().toLowerCase().trim();
            $('.student-row').each(function () {
                const row = $(this);
                const name = (row.data('student-name') || '').toLowerCase();
                const matches = name.includes(searchValue);
                row.toggleClass('is-hidden', !matches);
            });
        });
    }

    // 9. Attendance Index filtering & modal handling
    let attendanceModal = null;
    const editModalEl = document.getElementById('editPastAttendanceModal');
    if (editModalEl && typeof bootstrap !== 'undefined') {
        attendanceModal = bootstrap.Modal.getOrCreateInstance(editModalEl);
    }

    $(document).on('keyup', '#groupSearchInput', function () {
        filterGroupCards();
    });

    $(document).on('click', '.filter-btn', function () {
        $('.filter-btn').removeClass('active');
        $(this).addClass('active');
        filterGroupCards();
    });

    function filterGroupCards() {
        const searchValue = ($('#groupSearchInput').val() || '').toLowerCase().trim();
        const filterValue = $('.filter-btn.active').data('filter') || 'all';

        $('.group-card-item').each(function () {
            const card = $(this);
            const searchText = (card.data('search-text') || '').toLowerCase();
            const status = card.data('status');

            const matchesSearch = searchText.includes(searchValue);
            const matchesFilter = (filterValue === 'all') || (status === filterValue);
            card.toggleClass('is-hidden', !(matchesSearch && matchesFilter));
        });
    }

    $(document).on('click', '[data-action="open-edit-modal"]', function () {
        const groupId = $(this).data('group-id');
        const groupName = $(this).data('group-name');
        $('#modalGroupId').val(groupId);
        $('#modalGroupName').text(groupName);
        if (attendanceModal) {
            attendanceModal.show();
        } else if (editModalEl) {
            bootstrap.Modal.getOrCreateInstance(editModalEl).show();
        }
    });

    $(document).on('click', '[data-action="submit-edit-date"]', function () {
        const groupId = $('#modalGroupId').val();
        const date = $('#modalAttendanceDate').val();
        if (groupId && date) {
            if (attendanceModal) attendanceModal.hide();
            window.location.href = `/Attendance/EditAttendance?groupId=${groupId}&date=${date}`;
        }
    });

    // 10. Attendance report load trigger
    $(document).on('click', '#loadReport, [data-action="load-report"]', function () {
        loadReport();
    });

    if ($('#groupId').val() && $('#reportContainer').length) {
        loadReport();
    }

    // 11. Invoices Calculate Preview handler
    $(document).on('click', '#btnCalculate', function () {
        const groupId = $('#groupId').val();
        const fromDate = $('#fromDate').val();
        const toDate = $('#toDate').val();

        $.get('/Invoice/CalculatePreview', { groupId: groupId, fromDate: fromDate, toDate: toDate }, function (response) {
            $('#invoicePreview').html(response);
        });
    });

    // 12. Payment Modal Handlers (Bootstrap 5 Compatible & Double-submit Guarded)
    $(document).on('click', '[data-action="open-payment-modal"]', function () {
        const modalEl = document.getElementById('paymentModal');
        if (modalEl) {
            const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
            modal.show();
        }
    });

    $(document).on('click', '[data-action="submit-payment"]', function () {
        const modalEl = document.getElementById('paymentModal');
        if (!modalEl) return;

        const amountInput = document.getElementById('amount');
        const amount = amountInput ? parseFloat(amountInput.value) : 0;

        if (isNaN(amount) || amount <= 0) {
            alert('يرجى إدخال مبلغ صحيح أكبر من الصفر');
            if (amountInput) amountInput.focus();
            return;
        }

        const data = {
            studentId: parseInt(modalEl.getAttribute('data-student-id')),
            groupId: parseInt(modalEl.getAttribute('data-group-id')),
            invoiceId: parseInt(modalEl.getAttribute('data-invoice-id')),
            amount: amount
        };

        const submitBtn = this;
        submitBtn.disabled = true;

        $.ajax({
            url: '/Payment/Pay',
            method: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data),
            success: function () {
                const modalInstance = bootstrap.Modal.getInstance(modalEl);
                if (modalInstance) modalInstance.hide();
                alert('✅ تم الدفع بنجاح');
                location.reload();
            },
            error: function (xhr, status, error) {
                submitBtn.disabled = false;
                alert('❌ حدث خطأ أثناء تسجيل الدفع، يرجى المحاولة مرة أخرى.');
                console.error('Payment error:', error);
            }
        });
    });

    // 13. Auto-submit on change for date select in EditAttendance
    $(document).on('change', '[data-action="auto-submit-form"]', function () {
        this.form.submit();
    });

    // 14. Progress bar animation helper (reusable CSS classes, zero inline style mutation)
    const progressBar = document.querySelector('.progress-bar-animated');
    if (progressBar) {
        const targetWidth = progressBar.getAttribute('data-width') || '100%';
        progressBar.style.setProperty('--progress-target', targetWidth);
        progressBar.classList.add('progress-bar-fill-animated');
    }

    // 15. Initialize Charts if elements exist on the page
    initDashboardCharts();
    initAttendanceReportChart();
    initAdminStudentsChart();
}
 
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initializeCenterSystem);
} else {
    initializeCenterSystem();
}
