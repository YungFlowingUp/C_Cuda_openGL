#include "pch.h"
#include <vector>
#include <cmath>
#include <chrono>
#include <omp.h>

#define min(a, b) (((a) < (b)) ? (a) : (b))
#define max(a, b) (((a) > (b)) ? (a) : (b))

/*-----------------------------Последовательный-----------------------------*/ 

// Собеля
extern "C" __declspec(dllexport) double sobel_edge_detection_posled(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    int sobelX[3][3] = { {-1, 0, 1}, {-2, 0, 2}, {-1, 0, 1} };
    int sobelY[3][3] = { {-1, -2, -1}, {0, 0, 0}, {1, 2, 1} };

    auto start = std::chrono::high_resolution_clock::now();

    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            if (x == 0 || x == width - 1 || y == 0 || y == height - 1) {
                output[y * width + x] = input[y * width + x];
            }
            else {
                int gx = 0;
                int gy = 0;
                for (int i = -1; i <= 1; ++i) {
                    for (int j = -1; j <= 1; ++j) {

                        int gray_scale_input_xy = ((((input[(y + i) * width + (x + j)] & 0x00FF0000) >> 16)
                            + ((input[(y + i) * width + (x + j)] & 0x0000FF00) >> 8)
                            + (input[(y + i) * width + (x + j)] & 0x000000FF)) / 3);
                        gx += sobelX[i + 1][j + 1] * gray_scale_input_xy;
                        gy += sobelY[i + 1][j + 1] * gray_scale_input_xy;
                    }
                }
                int magnitude = static_cast<int>(std::sqrt(gx * gx + gy * gy));
                int gray;

                if (magnitude > threshold) { 
                    gray = min(255, max(0, magnitude));
                }
                else
                {
                    gray = 0;
                }

                output[y * width + x] = (255 << 24) | (gray << 16) | (gray << 8) | gray;
            }
        }
    }

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;
    return duration.count();
}

//Робертса
extern "C" __declspec(dllexport) double roberts_edge_detection_posled(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    int robertsX[2][2] = { {1, 0}, {0, -1} };
    int robertsY[2][2] = { {0, 1}, {-1, 0} };

    auto start = std::chrono::high_resolution_clock::now();

    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            if (x == 0 || x == width - 1 || y == 0 || y == height - 1) {
                output[y * width + x] = input[y * width + x];
            }
            else {
                int gx = 0;
                int gy = 0;

                for (int i = 0; i < 2; ++i) {
                    for (int j = 0; j < 2; ++j) {
                        int curX = x + j;
                        int curY = y + i;
                        if (curX >= 0 && curX < width && curY >= 0 && curY < height) {
                            int gray_scale_input_xy = ((((input[(curY)*width + (curX)] & 0x00FF0000) >> 16)
                                + ((input[(curY)*width + (curX)] & 0x0000FF00) >> 8)
                                + (input[(curY)*width + (curX)] & 0x000000FF)) / 3);
                            gx += robertsX[i][j] * gray_scale_input_xy;
                            gy += robertsY[i][j] * gray_scale_input_xy;
                        }
                    }
                }
                int magnitude = static_cast<int>(std::sqrt(gx * gx + gy * gy));
                int gray;

                if (magnitude > threshold) {
                    gray = min(255, max(0, magnitude));
                }
                else
                {
                    gray = 0;
                }

                output[y * width + x] = (255 << 24) | (gray << 16) | (gray << 8) | gray;
            }
        }
    }
    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;
    return duration.count();
}


/*-----------------------------OpenMP-----------------------------*/

// Собеля
extern "C" __declspec(dllexport) double sobel_edge_detection_openmp(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    int sobelX[3][3] = { {-1, 0, 1}, {-2, 0, 2}, {-1, 0, 1} };
    int sobelY[3][3] = { {-1, -2, -1}, {0, 0, 0}, {1, 2, 1} };

    auto start = std::chrono::high_resolution_clock::now();

#pragma omp parallel for collapse(2)
    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            if (x == 0 || x == width - 1 || y == 0 || y == height - 1) {
                output[y * width + x] = input[y * width + x];
            }
            else {
                int gx = 0;
                int gy = 0;
                for (int i = -1; i <= 1; ++i) {
                    for (int j = -1; j <= 1; ++j) {

                        int gray_scale_input_xy = ((((input[(y + i) * width + (x + j)] & 0x00FF0000) >> 16)
                            + ((input[(y + i) * width + (x + j)] & 0x0000FF00) >> 8)
                            + (input[(y + i) * width + (x + j)] & 0x000000FF)) / 3);
                        gx += sobelX[i + 1][j + 1] * gray_scale_input_xy;
                        gy += sobelY[i + 1][j + 1] * gray_scale_input_xy;
                    }
                }
                int magnitude = static_cast<int>(std::sqrt(gx * gx + gy * gy));
                int gray;

                if (magnitude > threshold) { 
                    gray = min(255, max(0, magnitude));
                }
                else
                {
                    gray = 0;
                }

                output[y * width + x] = (255 << 24) | (gray << 16) | (gray << 8) | gray;
            }
        }
    }

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;
    return duration.count();
}

// Робертса
extern "C" __declspec(dllexport) double roberts_edge_detection_openmp(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    int robertsX[2][2] = { {1, 0}, {0, -1} };
    int robertsY[2][2] = { {0, 1}, {-1, 0} };

    auto start = std::chrono::high_resolution_clock::now();

#pragma omp parallel for collapse(2)
    for (int y = 0; y < height; ++y) {
        for (int x = 0; x < width; ++x) {
            if (x == 0 || x == width - 1 || y == 0 || y == height - 1) {
                output[y * width + x] = input[y * width + x];
            }
            else {
                int gx = 0;
                int gy = 0;
                for (int i = 0; i < 2; ++i) {
                    for (int j = 0; j < 2; ++j) {
                        int curX = x + j;
                        int curY = y + i;
                        if (curX >= 0 && curX < width && curY >= 0 && curY < height) {
                            int gray_scale_input_xy = ((((input[(curY)*width + (curX)] & 0x00FF0000) >> 16)
                                + ((input[(curY)*width + (curX)] & 0x0000FF00) >> 8)
                                + (input[(curY)*width + (curX)] & 0x000000FF)) / 3);
                            gx += robertsX[i][j] * gray_scale_input_xy;
                            gy += robertsY[i][j] * gray_scale_input_xy;
                        }
                    }
                }
                int magnitude = static_cast<int>(std::sqrt(gx * gx + gy * gy));
                int gray;

                if (magnitude > threshold) {
                    gray = min(255, max(0, magnitude));
                }
                else
                {
                    gray = 0;
                }
                output[y * width + x] = (255 << 24) | (gray << 16) | (gray << 8) | gray;
            }
        }
    }
    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;
    return duration.count();
}