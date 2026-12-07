#include <algorithm>
#include <fstream>
#include <iostream>
#include <utility>
#include <vector>

using namespace std;
bool has_key(const vector<pair<int, int>> &to_check, int key) {
	for (pair<int, int> pair : to_check) {
		if (pair.first == key)
			return true;
	}
	return false;
}

bool comp(pair<int, int> a, pair<int, int> b) { return a.second > b.second; }

int main() {
	ifstream dataFile{"1/input.txt"};
	vector<pair<int, int>> data{};
	string line{};

	while (getline(dataFile, line)) {
		int id{stoi(line)};

		if (!has_key(data, id)) {
			data.push_back(pair<int, int>{id, 1});
			continue;
		}

		for (pair<int, int> &pair : data) {
			if (pair.first == id) {
				pair.second += 1;
			}
		}
	}

	sort(data.begin(), data.end(), comp);

	int i{data[data.size() - 1].first};
	int j{data[data.size() - 2].first};
	int k{data[data.size() - 3].first};

	int result{i * j * k};
	cout << result << endl;

	return 0;
}
