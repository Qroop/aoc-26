#include <algorithm>
#include <cstdlib>
#include <fstream>
#include <iostream>
#include <map>
#include <string>

using namespace std;

string get_program(char instruction) {
	string program{"r"};
	switch (instruction) {
	case '1':
		program += "rybryb";
		break;
	case '2':
		program += "vbgyor";
		break;
	case '3':
		program += "vvvvvv";
		break;
	case '4':
		program += "obbvb";
		break;
	case '5':
		ifstream file{"2/input.txt"};
		getline(file, program);
		program = "r" + program;
		break;
	}

	return program;
}

size_t calc_distance(int i, int j, size_t str_len) {
	size_t distance{str_len};

	if (i > j) { // We loop around
		distance = (str_len - i) + j;
	} else if (i < j) { // Normal
		distance = j - i;
	}

	return distance;
}

map<string, size_t> setup_distances(const string &pattern) {
	map<string, size_t> distances{};
	size_t l{pattern.length()};

	for (int i{0}; i < l; i++) {
		for (int j{0}; j < l; j++) {
			string key{pattern[i], pattern[j]};
			size_t distance{calc_distance(i, j, l)};
			distances[key] = distance;
		}
	}

	return distances;
}

int walk(map<string, size_t> &distances, const string &input_instruction) {
	int distance{0};
	const string instruction{input_instruction};

	for (int i{0}; i < instruction.length() - 1; i++) {
		string key{instruction[i], instruction[i + 1]};
		distance += distances[key];
	}

	return distance;
};

void sort_program(map<string, size_t>& distances, string &unsorted_program) {
	sort(unsorted_program.begin(), unsorted_program.end(), [&distances](char a, char b) {
		string s1{a, b};
		string s2{b, a};

		return distances[s1] < distances[s2];
	});
}

int main(int argc, char *argv[]) {
	if (argc <= 1) {
		cout << "Provide which program you'd like to run. 1, 2, 3 or 4" << endl;
		return 1;
	}

	const string pattern{"roygbv"};
	map<string, size_t> distances{setup_distances(pattern)};
	string program{get_program(*argv[1])};
	sort_program(distances, program);

	cout << walk(distances, program) << endl;

	return 0;
}
