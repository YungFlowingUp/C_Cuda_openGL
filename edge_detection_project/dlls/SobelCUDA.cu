#include <cuda_runtime.h>
#include <device_launch_parameters.h>
#include <cmath>
#include <chrono>

#define min(a, b) (((a) < (b)) ? (a) : (b))
#define max(a, b) (((a) > (b)) ? (a) : (b))

//Собеля
__global__ void sobel_edge_detection_kernel(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    int x = blockIdx.x * blockDim.x + threadIdx.x;
    int y = blockIdx.y * blockDim.y + threadIdx.y;

    if (x < width && y < height) {
        int sobelX[3][3] = { {-1, 0, 1}, {-2, 0, 2}, {-1, 0, 1} };
        int sobelY[3][3] = { {-1, -2, -1}, {0, 0, 0}, {1, 2, 1} };

        int gx = 0;
        int gy = 0;

        for (int i = -1; i <= 1; ++i) {
            for (int j = -1; j <= 1; ++j) {
                int curX = x + j;
                int curY = y + i;

                if (curX >= 0 && curX < width && curY >= 0 && curY < height) {
                    int gray_scale_input_xy = ((((input[(curY)*width + (curX)] & 0x00FF0000) >> 16)
                        + ((input[(curY)*width + (curX)] & 0x0000FF00) >> 8)
                        + (input[(curY)*width + (curX)] & 0x000000FF)) / 3);
                    gx += sobelX[i + 1][j + 1] * gray_scale_input_xy;
                    gy += sobelY[i + 1][j + 1] * gray_scale_input_xy;
                }
            }
        }

        float magnitude = sqrtf(static_cast<float>(gx * gx + gy * gy));
        int gray;
        if (magnitude > threshold) {
            gray = min(255, max(0, static_cast<int>(magnitude)));
        }    
        else
        {
            gray = 0;
        }     

        output[y * width + x] = (255 << 24) | (gray << 16) | (gray << 8) | gray;
    }
}

//Робертса
__global__ void roberts_edge_detection_kernel(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    int x = blockIdx.x * blockDim.x + threadIdx.x;
    int y = blockIdx.y * blockDim.y + threadIdx.y;

    if (x < width && y < height) {
        int robertsX[2][2] = { {1, 0}, {0, -1} };
        int robertsY[2][2] = { {0, 1}, {-1, 0} };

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
        float magnitude = sqrtf(static_cast<float>(gx * gx + gy * gy));
        int gray;

        if (magnitude > threshold) {
            gray = min(255, max(0, static_cast<int>(magnitude)));
        }
        else
        {
            gray = 0;
        }
        output[y * width + x] = (255 << 24) | (gray << 16) | (gray << 8) | gray;
    }
}

//Собеля
extern "C" __declspec(dllexport) double sobel_edge_detection_cuda(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    unsigned int* d_input;
    unsigned int* d_output;

    cudaMalloc((void**)&d_input, width * height * sizeof(unsigned int));
    cudaMalloc((void**)&d_output, width * height * sizeof(unsigned int));

    cudaMemcpy(d_input, input, width * height * sizeof(unsigned int), cudaMemcpyHostToDevice);

    dim3 threads(16, 16);
    dim3 blocks((width + threads.x - 1) / threads.x, (height + threads.y - 1) / threads.y);

    auto start = std::chrono::high_resolution_clock::now();

    sobel_edge_detection_kernel <<<blocks, threads>>> (d_input, d_output, width, height, threshold);
    cudaDeviceSynchronize();

    cudaMemcpy(output, d_output, width * height * sizeof(unsigned int), cudaMemcpyDeviceToHost);

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;

    cudaFree(d_input);
    cudaFree(d_output);

    
    return duration.count();
}

//Робертса
extern "C" __declspec(dllexport) double roberts_edge_detection_cuda(const unsigned int* input, unsigned int* output, int width, int height, int threshold) {
    unsigned int* d_input;
    unsigned int* d_output;

    cudaMalloc((void**)&d_input, width * height * sizeof(unsigned int));
    cudaMalloc((void**)&d_output, width * height * sizeof(unsigned int));

    cudaMemcpy(d_input, input, width * height * sizeof(unsigned int), cudaMemcpyHostToDevice);

    dim3 threads(16, 16);
    dim3 blocks((width + threads.x - 1) / threads.x, (height + threads.y - 1) / threads.y);

    auto start = std::chrono::high_resolution_clock::now();

    roberts_edge_detection_kernel <<<blocks, threads >>> (d_input, d_output, width, height, threshold);
    cudaDeviceSynchronize();

    cudaMemcpy(output, d_output, width * height * sizeof(unsigned int), cudaMemcpyDeviceToHost);

    auto end = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double> duration = end - start;

    cudaFree(d_input);
    cudaFree(d_output);
    
    return duration.count();
}