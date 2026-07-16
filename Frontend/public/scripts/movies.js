function loadMovies() {
   
        get("movies").then(movies => {

            let selectedLocation = localStorage.getItem("selectedLocation");

            get("theaters").then(theaters => {

                    let filteredMovies = movies;
                    if (selectedLocation) {
                        let theaterMovieIds = theaters
                            .filter(t => t.location === selectedLocation)
                            .flatMap(t => t.movieIds);

                        filteredMovies = movies.filter(m =>
                            theaterMovieIds.includes(Number(m.id))
                        );
                    }

                    let html = "";
                    filteredMovies.forEach(m => {
                        html += `
                            <div class="col-md-3 mb-4">
                                <div class="card movie-card">
                                    <img src="${m.Poster}" class="card-img-top">
                                    <div class="card-body">
                                        <h5>${m.Title}</h5>
                                        <p class="text-muted">${m.Genre}</p>

                                        <button class="btn btn-danger w-100"
                                            onclick="selectMovie('${m.id}')">
                                            Book Now
                                        </button>
                                    </div>
                                </div>
                            </div>
                        `;
                    });

                    document.getElementById("movies").innerHTML = html;
                });
        });
}

function selectMovie(id) {

    if (localStorage.getItem("login") !== "true") {
        alert("Please login first");
        loadPage("login.html");
        return;
    }

    localStorage.setItem("selectedMovie", id);

    document.getElementById("moviesection").style.display = "none";
    document.getElementById("theaterSection").style.display = "none";
    document.getElementById("content").innerHTML = "";

    loadTheatersByFlow(id); 
}

function viewMovies(theaterId) {

    if (localStorage.getItem("login") !== "true") {
        alert("Please login first");
        loadPage("login.html");
        return;
    }

    localStorage.setItem("selectedTheater", theaterId);
        get("theaters").then(theaters => {
            let theater = theaters.find(t => String(t.id) === String(theaterId));
            let movieIds = theater.movieIds;

                get("movies").then(movies => {
                    let filteredMovies = movies.filter(m =>
                        movieIds.some(id => String(id) == String(m.id))
                    );
                    let html = `<h4 class="mb-4">🎬 Select Movie</h4>
                    <div class="row">`;
                    filteredMovies.forEach(movie => {
                        html += `
                            <div class="col-md-4 col-lg-3 mb-4">
                                <div class="card h-100 shadow-sm movie-card"
                                    onclick="selectScreenForMovie('${movie.id}', '${theaterId}')">
                                    <!-- IMAGE -->
                                    <img src="${movie.Poster}" class="card-img-top movie-img">

                                    <!-- BODY -->
                                    <div class="card-body text-center">

                                        <h6 class="fw-bold">${movie.Title}</h6>
                                        <p class="text-muted small">${movie.Genre}</p>

                                        <button class="btn btn-danger btn-sm w-100"
                                            onclick="event.stopPropagation(); selectScreenForMovie('${movie.id}', '${theaterId}')">
                                            Select →
                                        </button>
                                    </div>
                                </div>
                            </div>
                        `;
                    });
                    document.getElementById("moviesection").style.display = "none";
                    document.getElementById("theaterSection").style.display = "none";
                    document.getElementById("content").innerHTML = html;
                });
        });
}