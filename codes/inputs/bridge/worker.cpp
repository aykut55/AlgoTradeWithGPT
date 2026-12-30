#include <iostream>
int main() {
    std::cout << R"({"language":"cpp","args":)" << std::cin.rdbuf() << "}";
    return std::cout ? 0 : 1;
}
