var carouselInterval = null;

function startCarousel(dotNetReference) {
    stopCarousel();
    carouselInterval = setInterval(function () {
        dotNetReference.invokeMethodAsync('NextSlide');
    }, 4000);
}

function stopCarousel() {
    if (carouselInterval !== null) {
        clearInterval(carouselInterval);
        carouselInterval = null;
    }
}

function updateCarouselSlides(currentIndex, totalSlides) {
    const slides = document.querySelectorAll('.carousel-slide');
    if (slides.length === 0) return;
    
    const wrapper = document.querySelector('.carousel-wrapper');
    if (!wrapper) return;
    
    const centerIndex = currentIndex;
    const slideWidth = 800;
    const isMobile = window.innerWidth < 768;
    const mobileSlideWidth = 400;
    const actualWidth = isMobile ? mobileSlideWidth : slideWidth;
    
    slides.forEach((slide, index) => {
        let offset = index - centerIndex;
        
        let translateX = 0;
        let scale = 1;
        let opacity = 1;
        let rotateY = 0;
        let zIndex = 10;
        let translateXValue = 0;
        
        if (isMobile) {
            if (offset === 0) {
                translateXValue = 0;
                scale = 1;
                opacity = 1;
                rotateY = 0;
                zIndex = 10;
            } else if (offset === -1) {
                translateXValue = -120;
                scale = 0.8;
                opacity = 0.8;
                rotateY = 5;
                zIndex = 2;
            } else if (offset === 1) {
                translateXValue = 120;
                scale = 0.8;
                opacity = 0.8;
                rotateY = -5;
                zIndex = 2;
            } else {
                translateXValue = offset > 0 ? 500 : -500;
                scale = 0.6;
                opacity = 0;
                rotateY = 0;
                zIndex = 0;
            }
        } else {
            if (offset === 0) {
                translateXValue = 0;
                scale = 1;
                opacity = 1;
                rotateY = 0;
                zIndex = 10;
            } else if (offset === -1) {
                translateXValue = -280;
                scale = 0.7;
                opacity = 0.7;
                rotateY = 10;
                zIndex = 2;
            } else if (offset === 1) {
                translateXValue = 280;
                scale = 0.7;
                opacity = 0.7;
                rotateY = -10;
                zIndex = 2;
            } else if (offset === -2) {
                translateXValue = -560;
                scale = 0.55;
                opacity = 0.5;
                rotateY = 15;
                zIndex = 1;
            } else if (offset === 2) {
                translateXValue = 560;
                scale = 0.55;
                opacity = 0.5;
                rotateY = -15;
                zIndex = 1;
            } else {
                translateXValue = offset > 0 ? 840 : -840;
                scale = 0.4;
                opacity = 0;
                rotateY = offset > 0 ? -20 : 20;
                zIndex = 0;
            }
        }
        
        slide.style.transform = `translateX(${translateXValue}px) scale(${scale}) rotateY(${rotateY}deg)`;
        slide.style.opacity = opacity;
        slide.style.zIndex = zIndex;
        
        if (offset === 0) {
            slide.style.boxShadow = '0 20px 60px rgba(0, 0, 0, 0.25)';
        } else {
            slide.style.boxShadow = '0 10px 40px rgba(0, 0, 0, 0.15)';
        }
    });
}

window.addEventListener('resize', function() {
    const slides = document.querySelectorAll('.carousel-slide');
    if (slides.length > 0) {
        const activeBtn = document.querySelector('.carousel-indicators button.active');
        if (activeBtn) {
            const onclickAttr = activeBtn.getAttribute('onclick');
            const match = onclickAttr?.match(/GoToSlide\((\d+)\)/);
            const currentSlide = match ? parseInt(match[1]) : 0;
            updateCarouselSlides(currentSlide, slides.length);
        }
    }
});
