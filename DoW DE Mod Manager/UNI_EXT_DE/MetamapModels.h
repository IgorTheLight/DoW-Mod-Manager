// MetamapModels.h - commander models on the Soulstorm campaign metamap (Dark Crusade style).
#pragma once

namespace MetamapModels {
	// Reads UNI_EXT.ini and, if enabled there, hooks the Soulstorm metamap so each
	// commander's model is moved onto its territory's "mrkr_<territory>_cmd" marker.
	void Install();
}
