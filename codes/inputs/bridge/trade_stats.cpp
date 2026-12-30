// Input is a nonempty JSON array of Int32 values serialized by BridgeTradeStats.csx.
#include <iostream>

int main() {
    char delimiter;
    if (!(std::cin >> delimiter) || delimiter != '[') return 1;
    long long net = 0;
    int wins = 0, losses = 0, flat = 0;
    do {
        int value;
        if (!(std::cin >> value >> delimiter)) return 1;
        net += value;
        if (value > 0) ++wins;
        else if (value < 0) ++losses;
        else ++flat;
    } while (delimiter == ',');
    if (delimiter != ']' || !(std::cin >> std::ws).eof()) return 1;
    std::cout << R"({"language":"cpp","count":)" << wins + losses + flat
              << R"(,"wins":)" << wins << R"(,"losses":)" << losses
              << R"(,"flat":)" << flat << R"(,"net":)" << net << "}\n";
    return std::cout ? 0 : 1;
}
