const shortUrlForm = document.getElementById("shortUrlForm");
const originalUrlInput = document.getElementById("OriginalUrl");
const resultSection = document.getElementById("resultSection");
const shortUrlResult = document.getElementById("shortUrlResult");



shortUrlForm.addEventListener("submit", async function (event) {

    event.preventDefault();

    const userUrl = originalUrlInput.value;

    try {

        const response = await fetch("/api/url/shorten", {
            method: "POST",
            headers: {
                "Content-Type": "application/x-www-form-urlencoded"
            },
            body: new URLSearchParams({
                userUrl: userUrl
            })
        });

        if (!response.ok) {
            alert("Something went wrong!");
            return;
        }

        const data = await response.json();

        console.log(data);

        shortUrlResult.value = data.shortUrl;

        resultSection.style.display = "block";

    }
    catch (error) {

        console.log(error);
        alert("Server connection failed!");

    }

});



const copyUrlBtn = document.getElementById("copyUrlBtn");

copyUrlBtn.addEventListener("click", async function () {

    const shortUrl = shortUrlResult.value;

    try {

        await navigator.clipboard.writeText(shortUrl);

        copyUrlBtn.innerText = "Copied!";

    }
    catch (error) {

        console.log(error);
        alert("Unable to copy URL!");

    }

});













