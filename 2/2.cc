#include <cstdlib>
#include <fstream>
#include <iostream>
#include <string>

using namespace std;

string get_instructions(char instruction) {
	string toReturn{};
	switch (instruction) {
	case '1':
		toReturn = "roygbv";
		break;
	case '2':
		toReturn = "vbgyor";
		break;
	case '3':
		toReturn = "vvvvvv";
		break;
	case '4':
		ifstream file{"2/input.txt"};
		getline(file, toReturn);
		break;
	}
	return toReturn;
}

int main(int argc, char *argv[]) {
	if (argc <= 1) {
		cout << "Provide which program you'd like to run. 1, 2, 3 or 4" << endl;
		return 1;
	}

	string instructions{get_instructions(*argv[1])};

	cout << instructions << endl;

	return 0;
}
