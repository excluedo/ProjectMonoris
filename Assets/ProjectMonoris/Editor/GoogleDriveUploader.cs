using UnityEngine;using UnityEditor;using System.IO;
using System.Text;
using System.Collections.Generic;
using Google.Apis.Drive.v3;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Upload;


namespace MonorisEngine.EditorTools
{

    public class GoogleDriveUploader
    {
        private const string FILE_NAME = "All_Scripts_Assam.txt";
        private const string DRIVE_FOLDER_ID = "1sTKORAagKFVjbAx_fMa96JeKc184Dcir"; // SSより転記

        [MenuItem("MonorisEngine/PushToDrive")]
        public static void PushToDrive()
        {
            Debug.Log("🚀 全ソースコードの同期を開始します。");
            UploadToDrive(CombineAllScripts());
        }

        // CombineAllScripts は変更ないので省略（中身は残してね！）

        private static void UploadToDrive(string content)
        {
            string credPath = Path.Combine(Application.dataPath, "ProjectMonoris/Editor/Credentials.json");
            string json = File.ReadAllText(credPath);

            // 【重要】スコープを「DriveFile」から「Drive（フルアクセス）」へ昇格！
            GoogleCredential credential = CredentialFactory.FromJson<ServiceAccountCredential>(json)
                .ToGoogleCredential()
                .CreateScoped(DriveService.Scope.Drive);

            var service = new DriveService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "MonorisDriveUploader",
            });

            byte[] byteArray = Encoding.UTF8.GetBytes(content);
            var memoryStream = new MemoryStream(byteArray);

            // 1. まずは検索
            var listRequest = service.Files.List();
            listRequest.Q = $"name = '{FILE_NAME}' and '{DRIVE_FOLDER_ID}' in parents and trashed = false";
            var existingFiles = listRequest.Execute().Files;

            if (existingFiles != null && existingFiles.Count > 0)
            {
                // 上書き
                string fileId = existingFiles[0].Id;
                var updateRequest = service.Files.Update(new Google.Apis.Drive.v3.Data.File(), fileId, memoryStream, "text/plain");
                var progress = updateRequest.Upload();
                CheckProgress(progress, "更新");
            }
            else
            {
                // 新規作成
                var fileMetadata = new Google.Apis.Drive.v3.Data.File()
                {
                    Name = FILE_NAME,
                    Parents = new List<string> { DRIVE_FOLDER_ID }
                };
                var createRequest = service.Files.Create(fileMetadata, memoryStream, "text/plain");
                var progress = createRequest.Upload();
                CheckProgress(progress, "爆誕");
            }
        }

        private static void CheckProgress(IUploadProgress progress, string actionName)
        {
            if (progress.Status == UploadStatus.Completed)
                Debug.Log($"✨ 聖典の{actionName}に完全勝利なのです！v(^o^)v");
            else if (progress.Status == UploadStatus.Failed)
                Debug.LogError($"🚫 {actionName}失敗……！！ 理由：{progress.Exception.Message}");
        }


        private static string CombineAllScripts()
        {
            StringBuilder sb = new StringBuilder();
            // Assets/Scripts フォルダ以下の全 .cs を取得（パスは環境に合わせて調整してね！）
            string[] files = Directory.GetFiles(Application.dataPath, "*.cs", SearchOption.AllDirectories);

            foreach (string file in files)
            {
                // 標準ライブラリなどは除外する「お行儀の良さ」
                if (file.Contains("Plugins") || file.Contains("Packages")) continue;

                sb.AppendLine($"// ==========================================");
                sb.AppendLine($"// FILE: {Path.GetFileName(file)}");
                sb.AppendLine($"// PATH: {file.Replace(Application.dataPath, "Assets")}");
                sb.AppendLine($"// ==========================================");
                sb.AppendLine(File.ReadAllText(file, System.Text.Encoding.UTF8));
                sb.AppendLine("\n");
            }
            return sb.ToString();
        }

        // End Of Class
    }

    // End Of Name Space
}
