function loadTheaters(movieId, location) {

    get("theaters").then(theaters => {

            let filtered = theaters.filter(t =>
                t.movieIds.includes(movieId) &&
                t.location === location
            );

            let html = `<h4>🎬 Select Theater</h4>`;
            filtered.forEach(t => {
                html += `                   
                    <div class="card theater-card mb-3 shadow-sm">
                        <div class="card-body d-flex justify-content-between align-items-center">
                            <div>
                                <h5 class="mb-1">${t.name}</h5>
                                <small class="text-muted">📍 ${t.location}</small>
                            </div>

                            <button class="btn btn-danger w-auto"
                                onclick="selectTheater(${t.id})">
                                Select
                            </button>
                        </div>
                    </div>
                `;
            });

            document.getElementById("content").innerHTML = html;
        });
}

function loadAllTheaters() {

        get("theaters").then(theaters => {

            let selectedLocation = localStorage.getItem("selectedLocation");

            let filtered = selectedLocation
                ? theaters.filter(t => t.location === selectedLocation)
                : theaters;

            let html = '<div class="row">'; 
            filtered.forEach(t => {

                html += `
                <div class="col-md-6 col-lg-4 mb-4">

                    <div class="theater-card p-3"
                         onclick="handleTheaterClick('${t.id}')">

                        <div class="d-flex justify-content-between align-items-start">

                            <!-- LEFT CONTENT -->
                            <div>
                                <h5 class="theater-title">🎬 ${t.name}</h5>
                                <p class="theater-location">📍 ${t.location}</p>
                            </div>

                            <!-- STATUS BADGE -->
                            <span class="badge bg-success">Open</span>
                        </div>

                        <!-- BUTTON -->
                        <div class="mt-3 text-end">
                            <button class="view-btn"
                                onclick="event.stopPropagation(); handleTheaterClick('${t.id}')">
                                View Movies <span>→</span>
                            </button>
                        </div>

                    </div>

                </div>
                `;
            });

            html += '</div>';

            document.getElementById("allTheaters").innerHTML = html;
        });
}

function handleTheaterClick(theaterId) {

    localStorage.setItem("selectedTheater", theaterId);
    viewMovies(theaterId);   // or your existing function
}

function loadTheatersByFlow(movieId) {

    let selectedLocation = localStorage.getItem("selectedLocation");

    get("theaters").then(theaters => {
            // Step 1: filter by movie
            let filtered = theaters.filter(t =>
                t.movieIds.some(id => String(id)== String(movieId))
            );

            // Step 2: apply location ONLY if selected
            if (selectedLocation && selectedLocation !== "") {
                filtered = filtered.filter(t =>
                    t.location === selectedLocation
                );
            }

            let html = `<h4>🎬 Select Theater</h4>`;

            if (filtered.length === 0) {
                html += `<p>No theaters available</p>`;
            }

            filtered.forEach(t => {

                html += `
                    <div class="app-card mb-3">
                        <div class="d-flex justify-content-between align-items-center">

                            <div>
                                <h4>${t.name}</h4>
                                <p>${t.location}</p>
                            </div>

                            <button class="app-btn" onclick="event.stopPropagation(); selectTheater('${t.id}')">
                                Select
                            </button>
                        </div>
                    </div>
                `;
            });

            document.getElementById("content").innerHTML = html;
        });
}

function selectTheater(theaterId) {

    if (localStorage.getItem("login") !== "true") {
        alert("Please login first");
        loadPage("login.html");
        return;
    }

    localStorage.setItem("selectedTheater", theaterId);

    let movieId = String(localStorage.getItem("selectedMovie"));

    get("screens").then(screens => {

            let filteredScreens = screens.filter(s =>
                String(s.theaterId) === String(theaterId) &&
                s.movieIds.some(id => String(id)== String(movieId))
            );

            let html = `<h4 class="mb-3">🎬 Select Screen</h4>`;

            if (filteredScreens.length === 0) {
                html += `<p>No screens available for this movie.</p>`;
            }

            filteredScreens.forEach(s => {
                html += `
                    <div class= "container mt-4">
                        <div class="app-card mb-3">
                            <div class="d-flex justify-content-between align-items-center">
                                <div>
                                    <h5>${s.name}</h5>
                                    <p class="text-muted">🎬 Screen</p>
                                </div>

                                <button class="app-btn"
                                    onclick="event.stopPropagation(); selectScreen('${s.id}')">
                                    Select
                                </button>
                            </div>
                        </div>
                    </div>
                `;
            });

            document.getElementById("content").innerHTML = html;
        });
}