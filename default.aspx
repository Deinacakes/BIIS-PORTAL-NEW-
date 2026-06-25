<%@ Page Title="Home" Language="C#" MasterPageFile="~/MasterRoot.Master" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="BIIS_PORTAL._default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="contentplaceholder_MasterRoot_Head" runat="server">
    <link href="assets/css/main.css" rel="stylesheet" />

    <!-- Font Awesome -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.2/css/all.min.css" rel="stylesheet" />
    <link href="../assets/css/default.css" rel="stylesheet" />
    <style>
        body {
            margin: 0;
            color: var(--text-primary);
            background-image: linear-gradient(135deg, rgba(4, 18, 42, 0.80) 0%, rgba(9, 35, 77, 0.74) 45%, rgba(6, 24, 58, 0.86) 100%), url('assets/images/BI background.jpg');
            background-size: cover !important;
            background-position: center !important;
            background-repeat: no-repeat !important;
            background-attachment: fixed !important;
            position: relative;
            overflow-x: hidden;
        }

            body::before {
                content: "";
                position: fixed;
                inset: 0;
                background: radial-gradient(circle at top left, rgba(243, 201, 25, 0.14), transparent 28%), radial-gradient(circle at top right, rgba(255, 255, 255, 0.08), transparent 24%), radial-gradient(circle at bottom center, rgba(18, 61, 130, 0.22), transparent 32%);
                pointer-events: none;
                z-index: 0;
            }
    </style>

    <script>
        let currentIndex = 0;
        let autoSlide;
        let activeFilter = "all";
        let searchTerm = "";

        function getTrack() {
            return document.getElementById("carouselTrack");
        }

        function getVisibleCards() {
            if (window.innerWidth <= 600) return 1;
            if (window.innerWidth <= 992) return 2;
            return 3;
        }

        function getSlides() {
            const track = getTrack();
            if (!track) return [];
            return Array.prototype.slice.call(track.querySelectorAll(".module-slide"));
        }

        function getVisibleSlides() {
            return getSlides().filter(function (slide) {
                return slide.style.display !== "none";
            });
        }

        function updateCarouselPosition() {
            const track = getTrack();
            if (!track) return;

            const visibleCards = getVisibleCards();
            const totalCards = getVisibleSlides().length;
            const maxIndex = Math.max(0, totalCards - visibleCards);

            if (currentIndex > maxIndex) currentIndex = maxIndex;
            if (currentIndex < 0) currentIndex = 0;

            if (totalCards === 0) {
                track.style.transform = "translateX(0)";
                return;
            }

            const movePercent = (100 / visibleCards) * currentIndex;
            track.style.transform = "translateX(-" + movePercent + "%)";
        }

        function moveCarousel(direction) {
            const visibleCards = getVisibleCards();
            const totalCards = getVisibleSlides().length;
            const maxIndex = Math.max(0, totalCards - visibleCards);

            if (totalCards <= visibleCards) {
                currentIndex = 0;
                updateCarouselPosition();
                return;
            }

            if (direction > 0) {
                if (currentIndex >= maxIndex) {
                    currentIndex = 0;
                } else {
                    currentIndex = Math.min(currentIndex + visibleCards, maxIndex);
                }
            } else {
                if (currentIndex <= 0) {
                    currentIndex = maxIndex;
                } else {
                    currentIndex = Math.max(currentIndex - visibleCards, 0);
                }
            }

            updateCarouselPosition();
        }

        function startAutoSlide() {
            stopAutoSlide();

            const track = getTrack();
            if (!track) return;

            autoSlide = setInterval(function () {
                moveCarousel(1);
            }, 3500);
        }

        function stopAutoSlide() {
            if (autoSlide) {
                clearInterval(autoSlide);
            }
        }

        function applyModuleFilters() {
            const slides = getSlides();
            const noModulesMessage = document.getElementById("noModulesMessage");
            let visibleCount = 0;

            slides.forEach(function (slide) {
                const filterValue = (slide.getAttribute("data-filter") || "").toLowerCase();
                const slideText = (slide.textContent || "").toLowerCase();

                const matchesFilter = activeFilter === "all" || filterValue.indexOf(activeFilter) !== -1;
                const matchesSearch = searchTerm === "" || slideText.indexOf(searchTerm) !== -1;

                if (matchesFilter && matchesSearch) {
                    slide.style.display = "";
                    visibleCount++;
                } else {
                    slide.style.display = "none";
                }
            });

            if (noModulesMessage) {
                noModulesMessage.style.display = visibleCount === 0 ? "block" : "none";
            }

            currentIndex = 0;
            updateCarouselPosition();
        }

        function setupModuleFilters() {
            const filterButtons = document.querySelectorAll("[data-module-filter]");

            filterButtons.forEach(function (button) {
                button.addEventListener("click", function () {
                    filterButtons.forEach(function (btn) {
                        btn.classList.remove("active");
                    });

                    button.classList.add("active");
                    activeFilter = (button.getAttribute("data-module-filter") || "all").toLowerCase();

                    applyModuleFilters();
                    startAutoSlide();
                });
            });
        }

        function setupModuleSearch() {
            const searchInput = document.getElementById("moduleSearchInput");
            const searchButton = document.getElementById("moduleSearchButton");

            if (!searchInput) return;

            function runSearch() {
                searchTerm = searchInput.value.trim().toLowerCase();
                applyModuleFilters();
                startAutoSlide();
            }

            searchInput.addEventListener("input", runSearch);

            searchInput.addEventListener("keydown", function (event) {
                if (event.key === "Enter") {
                    event.preventDefault();
                    runSearch();
                }
            });

            if (searchButton) {
                searchButton.addEventListener("click", runSearch);
            }
        }

        window.addEventListener("resize", function () {
            currentIndex = 0;
            updateCarouselPosition();
            startAutoSlide();
        });

        document.addEventListener("DOMContentLoaded", function () {
            const carousel = document.querySelector(".module-carousel");

            setupModuleFilters();
            setupModuleSearch();
            applyModuleFilters();

            if (carousel) {
                carousel.addEventListener("mouseenter", stopAutoSlide);
                carousel.addEventListener("mouseleave", startAutoSlide);
                startAutoSlide();
            }
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="contentplaceholder_MasterRoot_Content" runat="server">

    <% if (IS_USER_COMMISSIONER)
        { %>

    <!-- =========================
         COMMISSIONER VIEW
         ========================= -->
    <section class="home-shell">

        <!-- HERO -->
        <section class="hero-wrap">
            <div class="hero-logos">
                <img src="img/bi_bp_logo.png" alt="BI Logo" style="height: 130px; width: auto;" />
            </div>

            <h1 class="hero-title">BIIS PORTAL</h1>
            <p class="hero-subtitle">One System. Accurate Information. Efficient Service.</p>

            <div class="hero-search">
                <i class="fa-solid fa-magnifying-glass hero-search-icon"></i>

                <input
                    type="text"
                    id="moduleSearchInput"
                    placeholder="Search modules, reports, dashboards..." />

                <button
                    type="button"
                    id="moduleSearchButton"
                    class="hero-search-btn">
                    Search
                </button>
            </div>

            <div class="hero-filters">

                <button type="button"
                    class="filter-btn active"
                    data-module-filter="all">
                    All
                </button>

                <button type="button"
                    class="filter-btn"
                    data-module-filter="travel">
                    Travel Dashboard
                </button>

                <button type="button"
                    class="filter-btn"
                    data-module-filter="transactions">
                    Transactions Dashboard
                </button>

                <button type="button"
                    class="filter-btn"
                    data-module-filter="online">
                    E-Transactions
                </button>

                <button type="button"
                    class="filter-btn"
                    data-module-filter="personnel">
                    Personnel Dashboard
                </button>

                <button type="button"
                    class="filter-btn"
                    data-module-filter="cash">
                    Cash Collection
                </button>

                <button type="button"
                    class="filter-btn"
                    data-module-filter="library">
                    E-Library
                </button>

            </div>
        </section>


        <section class="portal-dashboard">
            <!-- MODULE CAROUSEL -->
            <section class="panel-section">
                <div class="panel-box">

                    <div class="module-panel-header">
                        <div class="module-panel-title">
                            <div class="module-panel-icon">
                                <i class="fa-solid fa-layer-group" aria-hidden="true"></i>
                            </div>

                            <div>
                                <span class="module-panel-kicker">BIIS Quick Access</span>
                                <h4>Available Modules</h4>

                            </div>
                        </div>
                    </div>

                    <div class="module-carousel">
                        <button type="button" class="carousel-btn prev" onclick="moveCarousel(-1)" aria-label="Previous modules">
                            <i class="fa-solid fa-chevron-left" aria-hidden="true"></i>
                        </button>

                        <div class="carousel-viewport">
                            <div class="carousel-track" id="carouselTrack">

                                <!-- Travel Dashboard -->
                                <div class="module-slide col s12 m6 l4 xl4" data-filter="dashboard travel">
                                    <a href="bi_stats/travel-dashboard-1.aspx" class="module-card-link">
                                        <article class="module-card">
                                            <div class="module-card-top">
                                                <div class="module-icon travel">
                                                    <i class="fa-solid fa-plane-departure" aria-hidden="true"></i>
                                                </div>
                                                <span class="module-badge">Dashboard</span>
                                            </div>

                                            <div class="module-card-body">
                                                <h5>Travel Dashboard</h5>
                                                <p>View travel statistics, analytics, and operational summaries.</p>
                                            </div>

                                            <div class="module-card-footer">
                                                <span>Open Module</span>
                                                <span class="module-arrow">
                                                    <i class="fa-solid fa-arrow-right" aria-hidden="true"></i>
                                                </span>
                                            </div>
                                        </article>
                                    </a>
                                </div>

                                <!-- Transaction Dashboard -->
                                <div class="module-slide col s12 m6 l4 xl4" data-filter="dashboard transactions">
                                    <a href="bi_stats/transaction_stats.aspx" class="module-card-link">
                                        <article class="module-card">
                                            <div class="module-card-top">
                                                <div class="module-icon transaction">
                                                    <i class="fa-solid fa-chart-line" aria-hidden="true"></i>
                                                </div>
                                                <span class="module-badge">Dashboard</span>
                                            </div>

                                            <div class="module-card-body">
                                                <h5>Transaction Dashboard</h5>
                                                <p>Access transaction insights, statistics, and system activity.</p>
                                            </div>

                                            <div class="module-card-footer">
                                                <span>Open Module</span>
                                                <span class="module-arrow">
                                                    <i class="fa-solid fa-arrow-right" aria-hidden="true"></i>
                                                </span>
                                            </div>
                                        </article>
                                    </a>
                                </div>

                                <!-- Online-Transaction -->
                                <div class="module-slide col s12 m6 l4 xl4" data-filter="transactions online">
                                    <a href="oas/transactions_statistics.aspx" class="module-card-link">
                                        <article class="module-card">
                                            <div class="module-card-top">
                                                <div class="module-icon online">
                                                    <i class="fa-solid fa-receipt" aria-hidden="true"></i>
                                                </div>
                                                <span class="module-badge">Online</span>
                                            </div>

                                            <div class="module-card-body">
                                                <h5>E-Transaction</h5>
                                                <p>Review online transaction records and digital service activity.</p>
                                            </div>

                                            <div class="module-card-footer">
                                                <span>Open Module</span>
                                                <span class="module-arrow">
                                                    <i class="fa-solid fa-arrow-right" aria-hidden="true"></i>
                                                </span>
                                            </div>
                                        </article>
                                    </a>
                                </div>

                                <!-- Personnel Dashboard -->
                                <div class="module-slide col s12 m6 l4 xl4" data-filter="dashboard personnel">
                                    <a href="bi_stats/personnel-dashboard-1.aspx" class="module-card-link">
                                        <article class="module-card">
                                            <div class="module-card-top">
                                                <div class="module-icon personnel">
                                                    <i class="fa-solid fa-users" aria-hidden="true"></i>
                                                </div>
                                                <span class="module-badge">HR</span>
                                            </div>

                                            <div class="module-card-body">
                                                <h5>Personnel Dashboard</h5>
                                                <p>Monitor personnel-related metrics, staffing reports, and summaries.</p>
                                            </div>

                                            <div class="module-card-footer">
                                                <span>Open Module</span>
                                                <span class="module-arrow">
                                                    <i class="fa-solid fa-arrow-right" aria-hidden="true"></i>
                                                </span>
                                            </div>
                                        </article>
                                    </a>
                                </div>

                                <!-- Cash Collection -->
                                <div class="module-slide col s12 m6 l4 xl4" data-filter="reports cash">
                                    <a href="statistics/cash_collection_stats.aspx" class="module-card-link">
                                        <article class="module-card">
                                            <div class="module-card-top">
                                                <div class="module-icon cash">
                                                    <i class="fa-solid fa-money-bill-wave" aria-hidden="true"></i>
                                                </div>
                                                <span class="module-badge">Reports</span>
                                            </div>

                                            <div class="module-card-body">
                                                <h5>Cash Collection</h5>
                                                <p>View collection summaries, financial statistics, and related reporting.</p>
                                            </div>

                                            <div class="module-card-footer">
                                                <span>Open Module</span>
                                                <span class="module-arrow">
                                                    <i class="fa-solid fa-arrow-right" aria-hidden="true"></i>
                                                </span>
                                            </div>
                                        </article>
                                    </a>
                                </div>

                                <!-- E-Library -->
                                <div class="module-slide col s12 m6 l4 xl4" data-filter="library resources digital">
                                    <a href="elibrary/view.aspx" class="module-card-link">
                                        <article class="module-card">
                                            <div class="module-card-top">
                                                <div class="module-icon online">
                                                    <i class="fa-solid fa-book-open-reader" aria-hidden="true"></i>
                                                </div>
                                                <span class="module-badge">Digital</span>
                                            </div>

                                            <div class="module-card-body">
                                                <h5>E-Library</h5>
                                                <p>Access digital learning materials, references, documents, and online educational resources.</p>
                                            </div>

                                            <div class="module-card-footer">
                                                <span>Open Module</span>
                                                <span class="module-arrow">
                                                    <i class="fa-solid fa-arrow-right" aria-hidden="true"></i>
                                                </span>
                                            </div>
                                        </article>
                                    </a>
                                </div>

                            </div>
                        </div>

                        <button type="button" class="carousel-btn next" onclick="moveCarousel(1)" aria-label="Next modules">
                            <i class="fa-solid fa-chevron-right" aria-hidden="true"></i>
                        </button>

                        <div id="noModulesMessage" class="no-modules-message">
                            <i class="fa-solid fa-circle-info" aria-hidden="true"></i>
                            No matching modules found.
                        </div>
                    </div>

                </div>
            </section>


           
                   




        </section>
    </section>


    <% }
        else
        { %>

    <!-- =========================
         REGULAR USER VIEW
         ========================= -->
    <div class="home-shell">

        <!-- HERO -->
        <section class="hero-wrap">
            <div class="hero-logos">
                <img src="img/bi_bp_logo.png" alt="BI Logo" style="height: 130px; width: auto;" />
            </div>

            <h1 class="hero-title">BIIS PORTAL</h1>
            <p class="hero-subtitle">One System. Accurate Information. Efficient Service.</p>

        </section>


        <div class="hero-search">
            <i class="fa-solid fa-magnifying-glass hero-search-icon"></i>
            <input type="text" placeholder="Search modules, reports, dashboards..." />
            <button type="button" class="hero-search-btn">Search</button>
        </div>

        <!-- SINGLE MODULE -->
        <section class="panel-section">
            <div class="panel-box">

                <div class="module-panel-header">
                    <div class="module-panel-title">
                        <div class="module-panel-icon">
                            <i class="fa-solid fa-layer-group" aria-hidden="true"></i>
                        </div>

                        <div>
                            <span class="module-panel-kicker">BIIS Quick Access</span>
                            <h4>Available Modules</h4>

                        </div>
                    </div>
                </div>

                <!-- E-Library -->
                <div class="module-slide col s12 m6 l4 xl4" data-filter="library resources digital">
                    <a href="elibrary/view.aspx" class="module-card-link">
                        <article class="module-card">
                            <div class="module-card-top">
                                <div class="module-icon online">
                                    <i class="fa-solid fa-book-open-reader" aria-hidden="true"></i>
                                </div>
                                <span class="module-badge">Digital</span>
                            </div>

                            <div class="module-card-body">
                                <h5>E-Library</h5>
                                <p>Access digital learning materials, references, documents, and online educational resources.</p>
                            </div>

                            <div class="module-card-footer">
                                <span>Open Module</span>
                                <span class="module-arrow">
                                    <i class="fa-solid fa-arrow-right" aria-hidden="true"></i>
                                </span>
                            </div>
                        </article>
                    </a>
                </div>

            </div>
        </section>



        <% }  %>
    </div>



</asp:Content>
