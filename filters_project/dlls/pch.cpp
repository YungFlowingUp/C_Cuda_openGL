#include "pch.h"
#include <vector>
#include <cmath>
#include <chrono>
#include <omp.h>
#include <random>

#define min(a, b) (((a) < (b)) ? (a) : (b))
#define max(a, b) (((a) > (b)) ? (a) : (b))

/*-----------------------------Последовательный-----------------------------*/ 

// Соль и перец
extern "C" __declspec(dllexport) void add_salt_and_pepper_noise(unsigned int* image_data, int* output_data, int width, int height, double noise) {
    // Генератор случайных чисел (Mersenne Twister)
    std::random_device rd;
    std::mt19937 gen(rd());
    std::uniform_real_distribution<> dis(0.0, 1.0);

    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            output_data[y * width + x] = image_data[y * width + x];
        }
    }

    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            double random_value = dis(gen);

            if (random_value < noise) {
                double salt_or_pepper = dis(gen);

                if (salt_or_pepper < 0.5) {
                    // Перец - черный пиксель
                    output_data[y * width + x] = 0xFF000000; // Альфа = 255, R=0, G=0, B=0
                }
                else {
                    // Соль - белый пиксель
                    output_data[y * width + x] = 0xFFFFFFFF; // Альфа = 255, R=255, G=255, B=255
                }
            }
        }
    }
}

// Инверсия
extern "C" __declspec(dllexport) double invert_image_posled(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    auto start = std::chrono::high_resolution_clock::now();

    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            unsigned int pixel = input[y * width + x];
            unsigned char alpha = (pixel >> 24) & 0xFF;
            unsigned char red = (pixel >> 16) & 0xFF;
            unsigned char green = (pixel >> 8) & 0xFF;
            unsigned char blue = pixel & 0xFF;

            int brightness = red + green + blue;

            unsigned char invertedRed = red;
            unsigned char invertedGreen = green;
            unsigned char invertedBlue = blue;

            if (brightness > threshold) {
                invertedRed = 255 - red;
                invertedGreen = 255 - green;
                invertedBlue = 255 - blue;
            }

            output[y * width + x] = (alpha << 24) | (invertedRed << 16) | (invertedGreen << 8) | invertedBlue;
        }
    }

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;
    return duration.count();
}

// Яркость
extern "C" __declspec(dllexport) double brightness_image_posled(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    auto start = std::chrono::high_resolution_clock::now();

    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            unsigned int pixel = input[y * width + x];

            unsigned char alpha = (pixel >> 24) & 0xFF;
            unsigned char red = (pixel >> 16) & 0xFF;
            unsigned char green = (pixel >> 8) & 0xFF;
            unsigned char blue = pixel & 0xFF;

            int new_red = static_cast<int>(red) + threshold;
            int new_green = static_cast<int>(green) + threshold;
            int new_blue = static_cast<int>(blue) + threshold;

            unsigned char clamped_red = (new_red < 0) ? 0 : (new_red > 255) ? 255 : static_cast<unsigned char>(new_red);
            unsigned char clamped_green = (new_green < 0) ? 0 : (new_green > 255) ? 255 : static_cast<unsigned char>(new_green);
            unsigned char clamped_blue = (new_blue < 0) ? 0 : (new_blue > 255) ? 255 : static_cast<unsigned char>(new_blue);

            output[y * width + x] = (alpha << 24) | (clamped_red << 16) | (clamped_green << 8) | clamped_blue;
        }
    }

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;
    return duration.count();
}

// Медианный
extern "C" __declspec(dllexport) double median_filter_posled(const unsigned int* input, unsigned int* output, int width, int height, int kernel_size) {
    auto start = std::chrono::high_resolution_clock::now();

    if (kernel_size <= 0 || kernel_size % 2 == 0) {
        return -1.0; 
    }

    int radius = kernel_size / 2;

    const int neighborhood_size = 49;

    
    unsigned char red_values[neighborhood_size];
    unsigned char green_values[neighborhood_size];
    unsigned char blue_values[neighborhood_size];

    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            int pixel_count = 0; 

            for (int i = -radius; i <= radius; ++i) {
                for (int j = -radius; j <= radius; ++j) {
                    int nx = x + j;
                    int ny = y + i;

                    if (nx >= 0 && nx < width && ny >= 0 && ny < height) {
                        unsigned int pixel = input[ny * width + nx];
                        red_values[pixel_count] = (pixel >> 16) & 0xFF;
                        green_values[pixel_count] = (pixel >> 8) & 0xFF;
                        blue_values[pixel_count] = pixel & 0xFF;
                        pixel_count++;
                    }
                }
            }

            for (int i = 1; i < pixel_count; ++i) {
                unsigned char key_red = red_values[i];
                unsigned char key_green = green_values[i];
                unsigned char key_blue = blue_values[i];
                int j = i - 1;

                while (j >= 0 && red_values[j] > key_red) {
                    red_values[j + 1] = red_values[j];
                    j = j - 1;
                }
                red_values[j + 1] = key_red;

                j = i - 1;
                while (j >= 0 && green_values[j] > key_green) {
                    green_values[j + 1] = green_values[j];
                    j = j - 1;
                }
                green_values[j + 1] = key_green;

                j = i - 1;
                while (j >= 0 && blue_values[j] > key_blue) {
                    blue_values[j + 1] = blue_values[j];
                    j = j - 1;
                }
                blue_values[j + 1] = key_blue;
            }

            unsigned char median_red = red_values[pixel_count / 2];
            unsigned char median_green = green_values[pixel_count / 2];
            unsigned char median_blue = blue_values[pixel_count / 2];

            unsigned int alpha = (input[y * width + x] >> 24) & 0xFF; // Сохраняем альфа-канал
            output[y * width + x] = (alpha << 24) | (median_red << 16) | (median_green << 8) | median_blue;
        }
    }

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;
    return duration.count();
}


/*-----------------------------OpenMP-----------------------------*/

// Инверсия
extern "C" __declspec(dllexport) double invert_image_openmp(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    auto start = std::chrono::high_resolution_clock::now();

#pragma omp parallel for collapse(2)
    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            unsigned int pixel = input[y * width + x];
            unsigned char alpha = (pixel >> 24) & 0xFF;
            unsigned char red = (pixel >> 16) & 0xFF;
            unsigned char green = (pixel >> 8) & 0xFF;
            unsigned char blue = pixel & 0xFF;

            int brightness = red + green + blue;

            unsigned char invertedRed = red;
            unsigned char invertedGreen = green;
            unsigned char invertedBlue = blue;

            if (brightness > threshold) {
                invertedRed = 255 - red;
                invertedGreen = 255 - green;
                invertedBlue = 255 - blue;
            }

            output[y * width + x] = (alpha << 24) | (invertedRed << 16) | (invertedGreen << 8) | invertedBlue;
        }
    }

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;
    return duration.count();
}

// Яркость
extern "C" __declspec(dllexport) double brightness_image_openmp(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    auto start = std::chrono::high_resolution_clock::now();

#pragma omp parallel for collapse(2)
    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            unsigned int pixel = input[y * width + x];

            unsigned char alpha = (pixel >> 24) & 0xFF;
            unsigned char red = (pixel >> 16) & 0xFF;
            unsigned char green = (pixel >> 8) & 0xFF;
            unsigned char blue = pixel & 0xFF;

            int new_red = static_cast<int>(red) + threshold;
            int new_green = static_cast<int>(green) + threshold;
            int new_blue = static_cast<int>(blue) + threshold;

            unsigned char clamped_red = (new_red < 0) ? 0 : (new_red > 255) ? 255 : static_cast<unsigned char>(new_red);
            unsigned char clamped_green = (new_green < 0) ? 0 : (new_green > 255) ? 255 : static_cast<unsigned char>(new_green);
            unsigned char clamped_blue = (new_blue < 0) ? 0 : (new_blue > 255) ? 255 : static_cast<unsigned char>(new_blue);

            output[y * width + x] = (alpha << 24) | (clamped_red << 16) | (clamped_green << 8) | clamped_blue;
        }
    }

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;
    return duration.count();
}

// Медианный
extern "C" __declspec(dllexport) double median_filter_openmp(const unsigned int* input, unsigned int* output, int width, int height, int kernel_size) {
    auto start = std::chrono::high_resolution_clock::now();

    if (kernel_size <= 0 || kernel_size % 2 == 0) {
        return -1.0;
    }

    int radius = kernel_size / 2;

    // Вычисляем правильный размер окрестности
    const int neighborhood_size = 49;

#pragma omp parallel for collapse(2)
    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            unsigned char red_values[neighborhood_size];
            unsigned char green_values[neighborhood_size];
            unsigned char blue_values[neighborhood_size];

            int pixel_count = 0;

            for (int i = -radius; i <= radius; ++i) {
                for (int j = -radius; j <= radius; ++j) {
                    int nx = x + j;
                    int ny = y + i;

                    if (nx >= 0 && nx < width && ny >= 0 && ny < height) {
                        unsigned int pixel = input[ny * width + nx];
                        red_values[pixel_count] = (pixel >> 16) & 0xFF;
                        green_values[pixel_count] = (pixel >> 8) & 0xFF;
                        blue_values[pixel_count] = pixel & 0xFF;
                        pixel_count++;
                    }
                }
            }

            for (int i = 1; i < pixel_count; ++i) {
                unsigned char key_red = red_values[i];
                unsigned char key_green = green_values[i];
                unsigned char key_blue = blue_values[i];
                int j = i - 1;

                while (j >= 0 && red_values[j] > key_red) {
                    red_values[j + 1] = red_values[j];
                    j = j - 1;
                }
                red_values[j + 1] = key_red;

                j = i - 1;
                while (j >= 0 && green_values[j] > key_green) {
                    green_values[j + 1] = green_values[j];
                    j = j - 1;
                }
                green_values[j + 1] = key_green;

                j = i - 1;
                while (j >= 0 && blue_values[j] > key_blue) {
                    blue_values[j + 1] = blue_values[j];
                    j = j - 1;
                }
                blue_values[j + 1] = key_blue;
            }

            // Находим медиану
            unsigned char median_red = red_values[pixel_count / 2];
            unsigned char median_green = green_values[pixel_count / 2];
            unsigned char median_blue = blue_values[pixel_count / 2];

            unsigned int alpha = (input[y * width + x] >> 24) & 0xFF; // Сохраняем альфа-канал
            output[y * width + x] = (alpha << 24) | (median_red << 16) | (median_green << 8) | median_blue;
        }
    }

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;
    return duration.count();
}