using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

#if UNITY_EDITOR
using UnityEditor;
using System.IO;
#endif

namespace Bonbongame.Ultils
{
    public class PhysicsMaterial2D : MonoBehaviour
    {
        [SerializeField] private Collider2D colider2D;
        public float friction = 0.4f;
        public float bounciness = 0f;

        // Start is called before the first frame update
        void Start()
        {
            if (colider2D.sharedMaterial == null)
                AddPhysicsMaterial2D();
        }
        public void AddPhysicsMaterial2D()
        {
            if (colider2D == null) colider2D = GetComponent<Collider2D>();
            UnityEngine.PhysicsMaterial2D temp = new UnityEngine.PhysicsMaterial2D();
            temp.friction = friction;
            temp.bounciness = bounciness;
            colider2D.sharedMaterial = temp;
        }
        [Button("Add PhysicsMaterial2D")]
        public void AddColliderIfObjectIsPrefabs()
        {
#if UNITY_EDITOR
            CreateAndAddPhysicsMaterial2DToPrefab();
#endif
        }

#if UNITY_EDITOR
        private void CreateAndAddPhysicsMaterial2DToPrefab()
        {
            // Tìm đường dẫn đến Prefab
            string prefabPath = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(gameObject);

            if (string.IsNullOrEmpty(prefabPath))
            {
                Debug.LogWarning("GameObject này không phải là Prefab hoặc không thuộc Prefab nào!");
                return;
            }

            // Lấy thư mục chứa Prefab
            string prefabDirectory = Path.GetDirectoryName(prefabPath);

            // Tạo tên file cho PhysicsMaterial2D
            string materialName = gameObject.name + "_PhysicsMaterial2D.physicsMaterial2D";
            string materialPath = Path.Combine(prefabDirectory, materialName).Replace("\\", "/");

            // Kiểm tra xem PhysicsMaterial2D đã tồn tại chưa
            UnityEngine.PhysicsMaterial2D physicsMat = AssetDatabase.LoadAssetAtPath<UnityEngine.PhysicsMaterial2D>(materialPath);

            if (physicsMat == null)
            {
                // Tạo PhysicsMaterial2D mới
                physicsMat = new UnityEngine.PhysicsMaterial2D();
                physicsMat.friction = friction;
                physicsMat.bounciness = bounciness;

                // Lưu asset
                AssetDatabase.CreateAsset(physicsMat, materialPath);
                AssetDatabase.SaveAssets();
                Debug.Log($"Đã tạo PhysicsMaterial2D tại: {materialPath}");
            }
            else
            {
                // Cập nhật giá trị nếu đã tồn tại
                physicsMat.friction = friction;
                physicsMat.bounciness = bounciness;
                EditorUtility.SetDirty(physicsMat);
                AssetDatabase.SaveAssets();
                Debug.Log($"Đã cập nhật PhysicsMaterial2D tại: {materialPath}");
            }

            // Gán PhysicsMaterial2D vào Collider2D
            if (colider2D == null) colider2D = GetComponent<Collider2D>();

            if (colider2D != null)
            {
                colider2D.sharedMaterial = physicsMat;

                // Lưu thay đổi vào Prefab
                PrefabUtility.RecordPrefabInstancePropertyModifications(colider2D);
                EditorUtility.SetDirty(gameObject);

                Debug.Log($"Đã add PhysicsMaterial2D vào {colider2D.name}");
            }
            else
            {
                Debug.LogWarning("Không tìm thấy Collider2D trên GameObject này!");
            }

            AssetDatabase.Refresh();
        }
#endif
        // Update is called once per frame
        void Update()
        {

        }
    }
}
