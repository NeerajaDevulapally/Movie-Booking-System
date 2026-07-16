function selectScreen(screenId) {

    if (localStorage.getItem("login") !== "true") {
        alert("Please login first");
        loadPage("login.html");
        return;
    }

    localStorage.setItem("selectedScreen", screenId);

    let movieId = String(localStorage.getItem("selectedMovie"));

    get("shows").then(shows => {

            get("movies").then(movies => {

                get("screens").then(screens => {

                    let filteredShows = shows.filter(show =>
                        String(show.screenId) == String(screenId) &&
                        String(show.movieId) == String(movieId)
                    );

                    let html = `<h4>🎬 Select Show</h4>`;

                    filteredShows.forEach(show => {

                        let movie = movies.find(m => String(m.id) == String(show.movieId));
                        let screen = screens.find(s => String(s.id) == String(show.screenId));

                        let movieName = movie ? movie.Title : "Unknown Movie";
                        let screenName = screen ? screen.name : "Unknown Screen";

                        html += `
                        <div class="app-card mb-3">
                            <div class="d-flex justify-content-between align-items-center">
                                <div>
                                    <h4>🎬 ${movieName}</h4>
                                    <p class="mb-1 style:font-size:22px">🎥 ${screenName}</p>
                                    <p class="mb-1 style:font-size:22px"">📅 ${show.date}</p>
                                    <p class="mb-1 style:font-size:22px"">⏰ ${show.time}</p>
                                    <p style:font-size:22px">💰 ${show.price}</p>
                                </div>

                                <button class="app-btn" 
                                    onclick="event.stopPropagation(); selectShow('${show.id}')">
                                    Select
                                </button>
                            </div>
                        </div>
                        `;
                    });

                    document.getElementById("content").innerHTML = html;
                });
            });
        });
}

function selectScreenForMovie(movieId, theaterId) {

    localStorage.setItem("selectedMovie", movieId);
    localStorage.setItem("selectedTheater", theaterId);

    get("screens").then(screens => {

            let filteredScreens = screens.filter(s =>
                String(s.theaterId) === String(theaterId) &&
                s.movieIds.some(id => String(id)== String(movieId))
            );

            let html = `<h4 class="mb-3">🖥 Select Screen</h4>`;
            if (filteredScreens.length === 0) {
                html += `<p>No screens available for this movie.</p>`;
            }

            filteredScreens.forEach(screen => {

                html += `
                    <div class= "container mt-4">
                        <div class="app-card mb-3">
                            <div class="d-flex justify-content-between align-items-center">
                                <div>
                                    <h5>${screen.name}</h5>
                                    <p class="text-muted">🎬 Screen</p>
                                </div>

                                <button class="app-btn"
                                    onclick="event.stopPropagation(); selectScreen('${screen.id}')">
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
