#include <cuda_runtime.h>
#include <device_launch_parameters.h>
#include <cmath>
#include <chrono>

#define min(a, b) (((a) < (b)) ? (a) : (b))
#define max(a, b) (((a) > (b)) ? (a) : (b))

// Инверсия
__global__ void invert_image_kernel(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    int x = blockIdx.x * blockDim.x + threadIdx.x;
    int y = blockIdx.y * blockDim.y + threadIdx.y;

    if (x < width && y < height) {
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

// Яркость
__global__ void brightness_image_kernel(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    int x = blockIdx.x * blockDim.x + threadIdx.x;
    int y = blockIdx.y * blockDim.y + threadIdx.y;

    if (x < width && y < height) {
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

// Медиана
__global__ void median_image_kernel(const unsigned int* input, unsigned int* output, int width, int height, int kernel_size) {
    int x = blockIdx.x * blockDim.x + threadIdx.x;
    int y = blockIdx.y * blockDim.y + threadIdx.y;

    if (x < width && y < height) {
        int radius = kernel_size / 2;
        const int neighborhood_size = 49;

        unsigned char red_values[neighborhood_size];
        unsigned char green_values[neighborhood_size];
        unsigned char blue_values[neighborhood_size];

        int pixel_count = 0;

        // Собираем значения пикселей в окрестности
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

// Инверсия выделение памяти
extern "C" __declspec(dllexport) double invert_image_cuda(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    unsigned int* d_input;
    unsigned int* d_output;

    // Выделяем память на GPU
    cudaMalloc((void**)&d_input, width * height * sizeof(unsigned int));
    cudaMalloc((void**)&d_output, width * height * sizeof(unsigned int));

    // Копируем данные с CPU на GPU
    cudaMemcpy(d_input, input, width * height * sizeof(unsigned int), cudaMemcpyHostToDevice);

    // Определяем размер сетки и блоков
    dim3 threads(16, 16);  // Размер блока (threadsPerBlock)
    dim3 blocks((width + threads.x - 1) / threads.x, (height + threads.y - 1) / threads.y); // Размер сетки (numBlocks)

    // Запускаем CUDA kernel
    auto start = std::chrono::high_resolution_clock::now();
    invert_image_kernel <<<blocks, threads >>> (d_input, d_output, width, height, threshold);
    cudaDeviceSynchronize();  // Ждем завершения всех потоков на GPU

    // Копируем результат с GPU на CPU
    cudaMemcpy(output, d_output, width * height * sizeof(unsigned int), cudaMemcpyDeviceToHost);

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;

    // Освобождаем память на GPU
    cudaFree(d_input);
    cudaFree(d_output);

    return duration.count();
}

// Яркость выделение памяти
extern "C" __declspec(dllexport) double brightness_image_cuda(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    unsigned int* d_input;
    unsigned int* d_output;

    // Выделяем память на GPU
    cudaMalloc((void**)&d_input, width * height * sizeof(unsigned int));
    cudaMalloc((void**)&d_output, width * height * sizeof(unsigned int));

    // Копируем данные с CPU на GPU
    cudaMemcpy(d_input, input, width * height * sizeof(unsigned int), cudaMemcpyHostToDevice);

    // Определяем размер сетки и блоков
    dim3 threads(16, 16);  // Размер блока (threadsPerBlock)
    dim3 blocks((width + threads.x - 1) / threads.x, (height + threads.y - 1) / threads.y); // Размер сетки (numBlocks)

    // Запускаем CUDA kernel
    auto start = std::chrono::high_resolution_clock::now();
    brightness_image_kernel <<<blocks, threads >>> (d_input, d_output, width, height, threshold);
    cudaDeviceSynchronize();  // Ждем завершения всех потоков на GPU

    // Копируем результат с GPU на CPU
    cudaMemcpy(output, d_output, width * height * sizeof(unsigned int), cudaMemcpyDeviceToHost);

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;

    // Освобождаем память на GPU
    cudaFree(d_input);
    cudaFree(d_output);

    return duration.count();
}

// Медиана выделение памяти
extern "C" __declspec(dllexport) double median_filter_cuda(const unsigned int* input, unsigned int* output, int width, int height, int kernel_size) {
    unsigned int* d_input;
    unsigned int* d_output;

    // Выделяем память на GPU
    cudaMalloc((void**)&d_input, width * height * sizeof(unsigned int));
    cudaMalloc((void**)&d_output, width * height * sizeof(unsigned int));

    // Копируем данные с CPU на GPU
    cudaMemcpy(d_input, input, width * height * sizeof(unsigned int), cudaMemcpyHostToDevice);

    // Определяем размер сетки и блоков
    dim3 threads(16, 16);  // Размер блока (threadsPerBlock)
    dim3 blocks((width + threads.x - 1) / threads.x, (height + threads.y - 1) / threads.y); // Размер сетки (numBlocks)

    // Запускаем CUDA kernel
    auto start = std::chrono::high_resolution_clock::now();
    median_image_kernel <<<blocks, threads>>> (d_input, d_output, width, height, kernel_size);
    cudaDeviceSynchronize();  // Ждем завершения всех потоков на GPU

    // Копируем результат с GPU на CPU
    cudaMemcpy(output, d_output, width * height * sizeof(unsigned int), cudaMemcpyDeviceToHost);

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;

    // Освобождаем память на GPU
    cudaFree(d_input);
    cudaFree(d_output);

    return duration.count();
}