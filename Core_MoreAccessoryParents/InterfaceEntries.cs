using System.Collections.Generic;
using System.Linq;

namespace KK_MoreAccessoryParents
{
	internal static class InterfaceEntries
	{
		internal static readonly BoneDropdown[] BoneList =
		{
				new BoneDropdown(
					 "Fingers", new[]
					 {
						  new BoneEntry("cf_j_little01_L", "Little F. Base Left"  , "cf_j_little01_R", "Little F. Base Right"  ),
						  new BoneEntry("cf_j_little02_L", "Little F. Center Left", "cf_j_little02_R", "Little F. Center Right"),
						  new BoneEntry("cf_j_little03_L", "Little F. Tip Left"   , "cf_j_little03_R", "Little F. Tip Right"   ),
						  new BoneEntry("cf_j_ring01_L"  , "Ring F. Base Left"    , "cf_j_ring01_R"  , "Ring F. Base Right"    ),
						  new BoneEntry("cf_j_ring02_L"  , "Ring F. Center Left"  , "cf_j_ring02_R"  , "Ring F. Center Right"  ),
						  new BoneEntry("cf_j_ring03_L"  , "Ring F. Tip Left"     , "cf_j_ring03_R"  , "Ring F. Tip Right"     ),
						  new BoneEntry("cf_j_middle01_L", "Middle F. Base Left"  , "cf_j_middle01_R", "Middle F. Base Right"  ),
						  new BoneEntry("cf_j_middle02_L", "Middle F. Center Left", "cf_j_middle02_R", "Middle F. Center Right"),
						  new BoneEntry("cf_j_middle03_L", "Middle F. Tip Left"   , "cf_j_middle03_R", "Middle F. Tip Right"   ),
						  new BoneEntry("cf_j_index01_L" , "Index F. Base Left"   , "cf_j_index01_R" , "Index F. Base Right"   ),
						  new BoneEntry("cf_j_index02_L" , "Index F. Center Left" , "cf_j_index02_R" , "Index F. Center Right" ),
						  new BoneEntry("cf_j_index03_L" , "Index F. Tip Left"    , "cf_j_index03_R" , "Index F. Tip Right"    ),
						  new BoneEntry("cf_j_thumb01_L" , "Thumb Base Left"      , "cf_j_thumb01_R" , "Thumb Base Right"      ),
						  new BoneEntry("cf_j_thumb02_L" , "Thumb Center Left"    , "cf_j_thumb02_R" , "Thumb Center Right"    ),
						  new BoneEntry("cf_j_thumb03_L" , "Thumb Tip Left"       , "cf_j_thumb03_R" , "Thumb Tip Right"       )
					 }),
				new BoneDropdown(
					 "Other", new[]
					 {
						  new BoneEntry("cf_s_siri_L", "Left Butt Cheek", "cf_s_siri_R", "Right Butt Cheek"),
						  new BoneEntry("cf_s_spine01", "Upper Waist"),
						  new BoneEntry("cf_s_spine02", "Lower Torso"),
						  new BoneEntry("cf_j_toes_L", "Left Toes", "cf_j_toes_R", "Right Toes"),
					 }),
				new BoneDropdown(
						 "SMAP Bones", new[]
						 {
							  new BoneEntry("cf_j_ana", "cf_j_ana"), new BoneEntry("cf_j_arm00_L", "cf_j_arm00_L"),
							  new BoneEntry("cf_j_arm00_R", "cf_j_arm00_R"), new BoneEntry("cf_j_backsk_C_01", "cf_j_backsk_C_01"),
							  new BoneEntry("cf_j_backsk_C_02", "cf_j_backsk_C_02"), new BoneEntry("cf_j_backsk_L_01", "cf_j_backsk_L_01"),
							  new BoneEntry("cf_j_backsk_L_02", "cf_j_backsk_L_02"), new BoneEntry("cf_j_backsk_R_01", "cf_j_backsk_R_01"),
							  new BoneEntry("cf_j_backsk_R_02", "cf_j_backsk_R_02"), new BoneEntry("cf_j_bnip02_L", "cf_j_bnip02_L"),
							  new BoneEntry("cf_j_bnip02_R", "cf_j_bnip02_R"), new BoneEntry("cf_j_bnip02root_L", "cf_j_bnip02root_L"),
							  new BoneEntry("cf_j_bnip02root_R", "cf_j_bnip02root_R"), new BoneEntry("cf_j_bust01_L", "cf_j_bust01_L"),
							  new BoneEntry("cf_j_bust01_L_01", "cf_j_bust01_L_01"), new BoneEntry("cf_j_bust01_R", "cf_j_bust01_R"),
							  new BoneEntry("cf_j_bust01_R_01", "cf_j_bust01_R_01"), new BoneEntry("cf_j_bust02_L", "cf_j_bust02_L"),
							  new BoneEntry("cf_j_bust02_L_01", "cf_j_bust02_L_01"), new BoneEntry("cf_j_bust02_R", "cf_j_bust02_R"),
							  new BoneEntry("cf_j_bust02_R_01", "cf_j_bust02_R_01"), new BoneEntry("cf_j_bust03_L", "cf_j_bust03_L"),
							  new BoneEntry("cf_j_bust03_L_01", "cf_j_bust03_L_01"), new BoneEntry("cf_j_bust03_R", "cf_j_bust03_R"),
							  new BoneEntry("cf_j_bust03_R_01", "cf_j_bust03_R_01"), new BoneEntry("cf_j_foot_L", "cf_j_foot_L"),
							  new BoneEntry("cf_j_foot_R", "cf_j_foot_R"), new BoneEntry("cf_j_forearm01_L", "cf_j_forearm01_L"),
							  new BoneEntry("cf_j_forearm01_R", "cf_j_forearm01_R"), new BoneEntry("cf_j_hand_L", "cf_j_hand_L"),
							  new BoneEntry("cf_j_hand_R", "cf_j_hand_R"), new BoneEntry("cf_j_head", "cf_j_head"),
							  new BoneEntry("cf_j_hips", "cf_j_hips"), new BoneEntry("cf_j_index04_L", "cf_j_index04_L"),
							  new BoneEntry("cf_j_index04_R", "cf_j_index04_R"), new BoneEntry("cf_j_kokan", "cf_j_kokan"),
							  new BoneEntry("cf_j_leg01_L", "cf_j_leg01_L"), new BoneEntry("cf_j_leg01_R", "cf_j_leg01_R"),
							  new BoneEntry("cf_j_leg03_L", "cf_j_leg03_L"), new BoneEntry("cf_j_leg03_R", "cf_j_leg03_R"),
							  new BoneEntry("cf_j_little04_L", "cf_j_little04_L"), new BoneEntry("cf_j_little04_R", "cf_j_little04_R"),
							  new BoneEntry("cf_j_middle04_L", "cf_j_middle04_L"), new BoneEntry("cf_j_middle04_R", "cf_j_middle04_R"),
							  new BoneEntry("cf_j_neck", "cf_j_neck"), new BoneEntry("cf_j_ring04_L", "cf_j_ring04_L"),
							  new BoneEntry("cf_j_ring04_R", "cf_j_ring04_R"), new BoneEntry("cf_j_root", "cf_j_root"),
							  new BoneEntry("cf_j_root_hit", "cf_j_root_hit"), new BoneEntry("cf_j_shoulder_L", "cf_j_shoulder_L"),
							  new BoneEntry("cf_j_shoulder_R", "cf_j_shoulder_R"), new BoneEntry("cf_j_siri_L", "cf_j_siri_L"),
							  new BoneEntry("cf_j_siri_L_01", "cf_j_siri_L_01"), new BoneEntry("cf_j_siri_R", "cf_j_siri_R"),
							  new BoneEntry("cf_j_siri_R_01", "cf_j_siri_R_01"), new BoneEntry("cf_j_sk_00_00", "cf_j_sk_00_00"),
							  new BoneEntry("cf_j_sk_00_01", "cf_j_sk_00_01"), new BoneEntry("cf_j_sk_00_02", "cf_j_sk_00_02"),
							  new BoneEntry("cf_j_sk_00_03", "cf_j_sk_00_03"), new BoneEntry("cf_j_sk_00_04", "cf_j_sk_00_04"),
							  new BoneEntry("cf_j_sk_00_05", "cf_j_sk_00_05"), new BoneEntry("cf_j_sk_01_00", "cf_j_sk_01_00"),
							  new BoneEntry("cf_j_sk_01_01", "cf_j_sk_01_01"), new BoneEntry("cf_j_sk_01_02", "cf_j_sk_01_02"),
							  new BoneEntry("cf_j_sk_01_03", "cf_j_sk_01_03"), new BoneEntry("cf_j_sk_01_04", "cf_j_sk_01_04"),
							  new BoneEntry("cf_j_sk_01_05", "cf_j_sk_01_05"), new BoneEntry("cf_j_sk_02_00", "cf_j_sk_02_00"),
							  new BoneEntry("cf_j_sk_02_01", "cf_j_sk_02_01"), new BoneEntry("cf_j_sk_02_02", "cf_j_sk_02_02"),
							  new BoneEntry("cf_j_sk_02_03", "cf_j_sk_02_03"), new BoneEntry("cf_j_sk_02_04", "cf_j_sk_02_04"),
							  new BoneEntry("cf_j_sk_02_05", "cf_j_sk_02_05"), new BoneEntry("cf_j_sk_03_00", "cf_j_sk_03_00"),
							  new BoneEntry("cf_j_sk_03_01", "cf_j_sk_03_01"), new BoneEntry("cf_j_sk_03_02", "cf_j_sk_03_02"),
							  new BoneEntry("cf_j_sk_03_03", "cf_j_sk_03_03"), new BoneEntry("cf_j_sk_03_04", "cf_j_sk_03_04"),
							  new BoneEntry("cf_j_sk_03_05", "cf_j_sk_03_05"), new BoneEntry("cf_j_sk_04_00", "cf_j_sk_04_00"),
							  new BoneEntry("cf_j_sk_04_01", "cf_j_sk_04_01"), new BoneEntry("cf_j_sk_04_02", "cf_j_sk_04_02"),
							  new BoneEntry("cf_j_sk_04_03", "cf_j_sk_04_03"), new BoneEntry("cf_j_sk_04_04", "cf_j_sk_04_04"),
							  new BoneEntry("cf_j_sk_04_05", "cf_j_sk_04_05"), new BoneEntry("cf_j_sk_05_00", "cf_j_sk_05_00"),
							  new BoneEntry("cf_j_sk_05_01", "cf_j_sk_05_01"), new BoneEntry("cf_j_sk_05_02", "cf_j_sk_05_02"),
							  new BoneEntry("cf_j_sk_05_03", "cf_j_sk_05_03"), new BoneEntry("cf_j_sk_05_04", "cf_j_sk_05_04"),
							  new BoneEntry("cf_j_sk_05_05", "cf_j_sk_05_05"), new BoneEntry("cf_j_sk_06_00", "cf_j_sk_06_00"),
							  new BoneEntry("cf_j_sk_06_01", "cf_j_sk_06_01"), new BoneEntry("cf_j_sk_06_02", "cf_j_sk_06_02"),
							  new BoneEntry("cf_j_sk_06_03", "cf_j_sk_06_03"), new BoneEntry("cf_j_sk_06_04", "cf_j_sk_06_04"),
							  new BoneEntry("cf_j_sk_06_05", "cf_j_sk_06_05"), new BoneEntry("cf_j_sk_07_00", "cf_j_sk_07_00"),
							  new BoneEntry("cf_j_sk_07_01", "cf_j_sk_07_01"), new BoneEntry("cf_j_sk_07_02", "cf_j_sk_07_02"),
							  new BoneEntry("cf_j_sk_07_03", "cf_j_sk_07_03"), new BoneEntry("cf_j_sk_07_04", "cf_j_sk_07_04"),
							  new BoneEntry("cf_j_sk_07_05", "cf_j_sk_07_05"), new BoneEntry("cf_j_spine01", "cf_j_spine01"),
							  new BoneEntry("cf_j_spine02", "cf_j_spine02"), new BoneEntry("cf_j_spine03", "cf_j_spine03"),
							  new BoneEntry("cf_j_spinesk_00", "cf_j_spinesk_00"), new BoneEntry("cf_j_spinesk_01", "cf_j_spinesk_01"),
							  new BoneEntry("cf_j_spinesk_02", "cf_j_spinesk_02"), new BoneEntry("cf_j_spinesk_03", "cf_j_spinesk_03"),
							  new BoneEntry("cf_j_spinesk_04", "cf_j_spinesk_04"), new BoneEntry("cf_j_spinesk_05", "cf_j_spinesk_05"),
							  new BoneEntry("cf_j_tang_01", "cf_j_tang_01"), new BoneEntry("cf_j_tang_02", "cf_j_tang_02"),
							  new BoneEntry("cf_j_tang_03", "cf_j_tang_03"), new BoneEntry("cf_j_tang_04", "cf_j_tang_04"),
							  new BoneEntry("cf_j_tang_05", "cf_j_tang_05"), new BoneEntry("cf_j_tang_L_03", "cf_j_tang_L_03"),
							  new BoneEntry("cf_j_tang_L_04", "cf_j_tang_L_04"), new BoneEntry("cf_j_tang_L_05", "cf_j_tang_L_05"),
							  new BoneEntry("cf_j_tang_R_03", "cf_j_tang_R_03"), new BoneEntry("cf_j_tang_R_04", "cf_j_tang_R_04"),
							  new BoneEntry("cf_j_tang_R_05", "cf_j_tang_R_05"), new BoneEntry("cf_j_tang2_L_05", "cf_j_tang2_L_05"),
							  new BoneEntry("cf_j_tang2_R_05", "cf_j_tang2_R_05"), new BoneEntry("cf_j_thigh00_L", "cf_j_thigh00_L"),
							  new BoneEntry("cf_j_thigh00_R", "cf_j_thigh00_R"), new BoneEntry("cf_j_thumb04_L", "cf_j_thumb04_L"),
							  new BoneEntry("cf_j_thumb04_R", "cf_j_thumb04_R"), new BoneEntry("cf_j_waist01", "cf_j_waist01"),
							  new BoneEntry("cf_j_waist02", "cf_j_waist02"), new BoneEntry("cf_s_ana", "cf_s_ana"),
							  new BoneEntry("cf_s_arm01_L", "cf_s_arm01_L"), new BoneEntry("cf_s_arm01_R", "cf_s_arm01_R"),
							  new BoneEntry("cf_s_arm02_L", "cf_s_arm02_L"), new BoneEntry("cf_s_arm02_L_hit", "cf_s_arm02_L_hit"),
							  new BoneEntry("cf_s_arm02_R", "cf_s_arm02_R"), new BoneEntry("cf_s_arm02_R_hit", "cf_s_arm02_R_hit"),
							  new BoneEntry("cf_s_arm03_L", "cf_s_arm03_L"), new BoneEntry("cf_s_arm03_R", "cf_s_arm03_R"),
							  new BoneEntry("cf_s_bnip01_L", "cf_s_bnip01_L"), new BoneEntry("cf_s_bnip01_R", "cf_s_bnip01_R"),
							  new BoneEntry("cf_s_bnip015_L", "cf_s_bnip015_L"), new BoneEntry("cf_s_bnip015_R", "cf_s_bnip015_R"),
							  new BoneEntry("cf_s_bnip02_L", "cf_s_bnip02_L"), new BoneEntry("cf_s_bnip02_R", "cf_s_bnip02_R"),
							  new BoneEntry("cf_s_bnip025_L", "cf_s_bnip025_L"), new BoneEntry("cf_s_bnip025_R", "cf_s_bnip025_R"),
							  new BoneEntry("cf_s_bnipacc_L", "cf_s_bnipacc_L"), new BoneEntry("cf_s_bnipacc_R", "cf_s_bnipacc_R"),
							  new BoneEntry("cf_s_bust00_L", "cf_s_bust00_L"), new BoneEntry("cf_s_bust00_R", "cf_s_bust00_R"),
							  new BoneEntry("cf_s_bust01_L", "cf_s_bust01_L"), new BoneEntry("cf_s_bust01_R", "cf_s_bust01_R"),
							  new BoneEntry("cf_s_bust02_L", "cf_s_bust02_L"), new BoneEntry("cf_s_bust02_R", "cf_s_bust02_R"),
							  new BoneEntry("cf_s_bust03_L", "cf_s_bust03_L"), new BoneEntry("cf_s_bust03_R", "cf_s_bust03_R"),
							  new BoneEntry("cf_s_elbo_L", "cf_s_elbo_L"), new BoneEntry("cf_s_elbo_R", "cf_s_elbo_R"),
							  new BoneEntry("cf_s_elboback_L", "cf_s_elboback_L"), new BoneEntry("cf_s_elboback_R", "cf_s_elboback_R"),
							  new BoneEntry("cf_s_forearm01_L", "cf_s_forearm01_L"), new BoneEntry("cf_s_forearm01_R", "cf_s_forearm01_R"),
							  new BoneEntry("cf_s_forearm02_L", "cf_s_forearm02_L"), new BoneEntry("cf_s_forearm02_L_hit", "cf_s_forearm02_L_hit"),
							  new BoneEntry("cf_s_forearm02_R", "cf_s_forearm02_R"), new BoneEntry("cf_s_forearm02_R_hit", "cf_s_forearm02_R_hit"),
							  new BoneEntry("cf_s_hand_L", "cf_s_hand_L"), new BoneEntry("cf_s_hand_L_hit", "cf_s_hand_L_hit"),
							  new BoneEntry("cf_s_hand_R", "cf_s_hand_R"), new BoneEntry("cf_s_hand_R_hit", "cf_s_hand_R_hit"),
							  new BoneEntry("cf_s_head", "cf_s_head"), new BoneEntry("cf_s_kneeB_L", "cf_s_kneeB_L"),
							  new BoneEntry("cf_s_kneeB_R", "cf_s_kneeB_R"), new BoneEntry("cf_s_leg_L", "cf_s_leg_L"),
							  new BoneEntry("cf_s_leg_R", "cf_s_leg_R"), new BoneEntry("cf_s_leg01_L", "cf_s_leg01_L"),
							  new BoneEntry("cf_s_leg01_R", "cf_s_leg01_R"), new BoneEntry("cf_s_leg02_L", "cf_s_leg02_L"),
							  new BoneEntry("cf_s_leg02_R", "cf_s_leg02_R"), new BoneEntry("cf_s_leg03_L", "cf_s_leg03_L"),
							  new BoneEntry("cf_s_leg03_R", "cf_s_leg03_R"), new BoneEntry("cf_s_neck", "cf_s_neck"),
							  new BoneEntry("cf_s_shoulder02_L", "cf_s_shoulder02_L"), new BoneEntry("cf_s_shoulder02_R", "cf_s_shoulder02_R"),
							  new BoneEntry("cf_s_spine03", "cf_s_spine03"), new BoneEntry("cf_s_thigh01_L", "cf_s_thigh01_L"),
							  new BoneEntry("cf_s_thigh01_R", "cf_s_thigh01_R"), new BoneEntry("cf_s_thigh02_L", "cf_s_thigh02_L"),
							  new BoneEntry("cf_s_thigh02_R", "cf_s_thigh02_R"), new BoneEntry("cf_s_thigh03_L", "cf_s_thigh03_L"),
							  new BoneEntry("cf_s_thigh03_R", "cf_s_thigh03_R"), new BoneEntry("cf_s_waist01", "cf_s_waist01"),
							  new BoneEntry("cf_s_waist02", "cf_s_waist02"), new BoneEntry("cf_s_wrist_L", "cf_s_wrist_L"),
							  new BoneEntry("cf_s_wrist_R", "cf_s_wrist_R"),
						 }),
		  };

		public static readonly string[] AllBones = BoneList.SelectMany(x => x.GetBoneNames(false)).ToArray();

		public static readonly string[] FancyBoneNames = BoneList.SelectMany(x => x.GetBoneNames(true)).ToArray();

		public static string FindReverseBone(string boneName)
		{
			foreach (var entry in BoneList.SelectMany(dd => dd.Bones))
			{
				if (entry.Left == boneName)
					return entry.HasSides ? entry.Right : string.Empty;
			}
			return string.Empty;
		}

		internal sealed class BoneDropdown
		{
			public BoneDropdown(string name, BoneEntry[] bones)
			{
				Name = name;
				Bones = bones;
			}

			public IEnumerable<string> GetBoneNames(bool fancy)
			{
				if (fancy)
					return Bones.SelectMany(
					y => y.HasSides ? new[] { y.LeftFancy, y.RightFancy } : new[] { y.LeftFancy });

				return Bones.SelectMany(
					 y => y.HasSides ? new[] { y.Left, y.Right } : new[] { y.Left });
			}

			internal BoneEntry[] Bones { get; }
			public string Name { get; }
		}

		internal sealed class BoneEntry
		{
			public BoneEntry(string left, string leftFancy) : this(left, leftFancy, null, null) { }

			public BoneEntry(string left, string leftFancy, string right, string rightFancy)
			{
				Left = left;
				Right = right;
				LeftFancy = leftFancy;
				RightFancy = rightFancy;
			}

			public bool HasSides => Right != null;

			public string Left { get; }
			public string LeftFancy { get; }
			public string Right { get; }
			public string RightFancy { get; }
		}
	}
}
