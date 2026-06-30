window.portalCharts = {
    renderScoreTrend(labels, scores) {
        const canvas = document.getElementById("scoreTrendChart");
        if (!canvas || !window.Chart) {
            return;
        }

        const safeLabels = labels.length ? labels : ["No interviews"];
        const safeScores = scores.length ? scores : [0];

        new Chart(canvas, {
            type: "line",
            data: {
                labels: safeLabels,
                datasets: [{
                    label: "Interview score",
                    data: safeScores,
                    borderColor: "#2563eb",
                    backgroundColor: "rgba(37, 99, 235, .12)",
                    fill: true,
                    tension: .35,
                    pointRadius: 4,
                    pointBackgroundColor: "#19c37d"
                }]
            },
            options: {
                responsive: true,
                scales: {
                    y: {
                        beginAtZero: true,
                        max: 100,
                        ticks: {
                            callback: value => `${value}%`
                        }
                    }
                },
                plugins: {
                    legend: {
                        display: false
                    }
                }
            }
        });
    }
};
