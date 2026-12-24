// SigScan.h - byte signature parsing and scanning.
// Pure C++ (no Windows APIs), so it can be unit-tested outside the game.
#pragma once

#include <cstddef>
#include <cstdint>
#include <cstring>
#include <optional>
#include <string>
#include <vector>

namespace SigScan {

	// One signature byte; wildcard == true matches any value ("??" in the pattern).
	struct SigByte {
		uint8_t value;
		bool wildcard;
	};

	// Parses an IDA-style pattern such as "8B 05 ?? ?? ?? ?? 4C 3B F0".
	// Returns an empty vector if the pattern is malformed.
	inline std::vector<SigByte> Parse(const char* pattern) {
		std::vector<SigByte> out;
		const char* p = pattern;
		while (*p) {
			if (*p == ' ') { ++p; continue; }
			if (p[0] == '?') {
				out.push_back({ 0, true });
				p += (p[1] == '?') ? 2 : 1;
				continue;
			}
			auto hex = [](char c) -> int {
				if (c >= '0' && c <= '9') return c - '0';
				if (c >= 'a' && c <= 'f') return c - 'a' + 10;
				if (c >= 'A' && c <= 'F') return c - 'A' + 10;
				return -1;
			};
			int hi = hex(p[0]);
			int lo = p[1] ? hex(p[1]) : -1;
			if (hi < 0 || lo < 0) return {};
			out.push_back({ static_cast<uint8_t>((hi << 4) | lo), false });
			p += 2;
		}
		return out;
	}

	// Returns every offset in [data, data+size) where the signature matches.
	inline std::vector<size_t> FindAll(const uint8_t* data, size_t size, const std::vector<SigByte>& sig) {
		std::vector<size_t> hits;
		if (sig.empty() || size < sig.size()) return hits;
		const size_t last = size - sig.size();
		for (size_t i = 0; i <= last; ++i) {
			bool match = true;
			for (size_t j = 0; j < sig.size(); ++j) {
				if (!sig[j].wildcard && data[i + j] != sig[j].value) { match = false; break; }
			}
			if (match) hits.push_back(i);
		}
		return hits;
	}

	// Returns the offset of the single match, or nothing if there are zero or several matches.
	// A signature that matches more than once is treated as unusable: patching the wrong
	// spot is worse than not patching at all.
	inline std::optional<size_t> FindUnique(const uint8_t* data, size_t size, const std::vector<SigByte>& sig) {
		auto hits = FindAll(data, size, sig);
		if (hits.size() != 1) return std::nullopt;
		return hits[0];
	}

	// Resolves a RIP-relative operand: the instruction starts at 'insn', its 32-bit displacement
	// is at insn + dispOffset, and the instruction is insnLength bytes long.
	inline const uint8_t* ResolveRipRelative(const uint8_t* insn, int dispOffset, int insnLength) {
		int32_t disp;
		std::memcpy(&disp, insn + dispOffset, sizeof(disp));
		return insn + insnLength + disp;
	}
}
