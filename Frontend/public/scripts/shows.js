// store show selection
function selectShow(showId) {

    if (localStorage.getItem("login") !== "true") {
        alert("Please login first");
        loadPage("login.html");
        return;
    }

    localStorage.setItem("selectedShow", showId);

    get("shows").then(shows => {

            let show = shows.find(s =>
                String(s.id) === String(showId)
            );

            if (!show) {
                alert("Show not found!");
                return;
            }

            loadBooking(show);
        })
        .catch(err => {
            console.error("Error loading show:", err);
        });
}

function viewShows(theaterId) {

    if (localStorage.getItem("login") !== "true") {
        alert("Please login to view shows");
        loadPage("login.html");
        return;
    }

    let selectedMovieId = localStorage.getItem("selectedMovie");

    get("screens").then(screens => {

            let theaterScreens = screens.filter(s =>
                String(s.theaterId) === String(theaterId)
            );

            let screenIds = theaterScreens.map(s => String(s.id));

            get("shows").then(shows => {

                    get("movies").then(movies => {

                            let filtered;
                            if (selectedMovieId) {
                                filtered = shows.filter(show =>
                                    screenIds.some(id => String(id) == String(shows.screenId)) &&
                                    String(show.movieId) === String(selectedMovieId)
                                );
                            } else {
                                filtered = shows.filter(show =>
                                    screenIds.some(id => String(id) == String(shows.screenId))
                                );
                            }

                            let html = `<h4 class="mb-3">🎬 Available Shows</h4>`;

                            if (filtered.length === 0) {
                                html += `<p>No shows available.</p>`;
                            }

                            filtered.forEach(show => {

                                // 🎬 Movie Name
                                let movie = movies.find(m =>
                                    Number(m.id) === Number(show.movieId)
                                );
                                let movieName = movie ? movie.Title : "Unknown Movie";

                                // 🖥 Screen Name (from screens list)
                                let screen = screens.find(s =>
                                    Number(s.id) === Number(show.screenId)
                                );
                                let screenName = screen ? screen.name : "Unknown Screen";

                                html += `
                                    <div class="card mb-3 shadow-sm">
                                        <div class="card-body d-flex justify-content-between align-items-center">

                                            <div>
                                                <h5 class="mb-1">🎬 ${movieName}</h5>
                                                <p class="mb-1">🖥 Screen: ${screenName}</p>
                                                <p class="mb-1">📅 ${show.date}</p>
                                                <p class="mb-1">⏰ ${show.time}</p>
                                                <small class="text-muted">💰 ₹${show.price}</small>
                                            </div>

                                            <button class="btn btn-success btn-sm"
                                                onclick="selectShow(${show.id})">
                                                Select Show
                                            </button>

                                        </div>
                                    </div>
                                `;
                            });

                            document.getElementById("moviesection").style.display = "none";
                            document.getElementById("theaterSection").style.display = "none";
                            document.getElementById("content").innerHTML = html;
                        });
                });
        })
        .catch(err => {
            console.error("Error loading shows:", err);
        });
}