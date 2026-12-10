// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class StartSessionRunRequest : TeaModel {
        /// <summary>
        /// <para>与 Resume 恰选一项，携带用户本轮的新问题。</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public StartSessionRunRequestMessage Message { get; set; }
        public class StartSessionRunRequestMessage : TeaModel {
            /// <summary>
            /// <para>可选用户消息 UUID。省略时根据 SessionId 和 RunId 稳定派生。原样重试时保留原选择。</para>
            /// 
            /// <b>Example:</b>
            /// <para>7a048d11-7db9-51e0-ae5d-2014369051d6</para>
            /// </summary>
            [NameInMap("MessageId")]
            [Validation(Required=false)]
            public string MessageId { get; set; }

            /// <summary>
            /// <para>用户的非空白问题，长度为 1–200000 个 UTF-16 码元。超长时返回 InvalidText。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>验证登录是否成功</para>
            /// </summary>
            [NameInMap("Text")]
            [Validation(Required=false)]
            public string Text { get; set; }

        }

        /// <summary>
        /// <para>本轮使用的工作空间资源引用，可省略。已解析的文档或图片使用 KnowledgeRefs。</para>
        /// </summary>
        [NameInMap("Resources")]
        [Validation(Required=false)]
        public StartSessionRunRequestResources Resources { get; set; }
        public class StartSessionRunRequestResources : TeaModel {
            /// <summary>
            /// <para>引用已完成上传的文件。临时测试输入使用 CHAT_ATTACHMENT 返回的 UploadId 和 Usage=test_input。</para>
            /// </summary>
            [NameInMap("Attachments")]
            [Validation(Required=false)]
            public List<StartSessionRunRequestResourcesAttachments> Attachments { get; set; }
            public class StartSessionRunRequestResourcesAttachments : TeaModel {
                /// <summary>
                /// <para>上传 ID。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>62911584-31ea-5300-a449-e1d87f2cb843</para>
                /// </summary>
                [NameInMap("UploadId")]
                [Validation(Required=false)]
                public string UploadId { get; set; }

                /// <summary>
                /// <para>用量。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test_input</para>
                /// </summary>
                [NameInMap("Usage")]
                [Validation(Required=false)]
                public string Usage { get; set; }

            }

            /// <summary>
            /// <para>最多 10 项。每项传 KnowledgeBaseId，另从 FileId 或 DirectoryPath 中恰选一项。</para>
            /// </summary>
            [NameInMap("KnowledgeRefs")]
            [Validation(Required=false)]
            public List<StartSessionRunRequestResourcesKnowledgeRefs> KnowledgeRefs { get; set; }
            public class StartSessionRunRequestResourcesKnowledgeRefs : TeaModel {
                /// <summary>
                /// <para>相对于知识库根目录的路径。</para>
                /// 
                /// <b>Example:</b>
                /// <para>regression/login</para>
                /// </summary>
                [NameInMap("DirectoryPath")]
                [Validation(Required=false)]
                public string DirectoryPath { get; set; }

                /// <summary>
                /// <para>文件 ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>e558484f-2726-5c7c-8d7f-917dec4c80eb</para>
                /// </summary>
                [NameInMap("FileId")]
                [Validation(Required=false)]
                public string FileId { get; set; }

                /// <summary>
                /// <para>知识库 ID。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>bb8ffd40-5fad-5833-872b-13cd89778b3e</para>
                /// </summary>
                [NameInMap("KnowledgeBaseId")]
                [Validation(Required=false)]
                public string KnowledgeBaseId { get; set; }

            }

            /// <summary>
            /// <para>从测试对象查询取得。current_object 仅引用当前对象。agent_snapshot 使用 ObjectType=agent，并携带对应 Revision 和 Digest。</para>
            /// </summary>
            [NameInMap("TestObjectRefs")]
            [Validation(Required=false)]
            public List<StartSessionRunRequestResourcesTestObjectRefs> TestObjectRefs { get; set; }
            public class StartSessionRunRequestResourcesTestObjectRefs : TeaModel {
                /// <summary>
                /// <para>引用内容的摘要，用于核对所引用的版本。</para>
                /// 
                /// <b>Example:</b>
                /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
                /// </summary>
                [NameInMap("Digest")]
                [Validation(Required=false)]
                public string Digest { get; set; }

                /// <summary>
                /// <para>所引用资源的标识，须与引用类型匹配。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>124f1851-aa33-5046-9089-7cbf1149338e</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>测试对象所属类型，用于区分 Web 应用、服务、智能体或技能。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>web_app</para>
                /// </summary>
                [NameInMap("ObjectType")]
                [Validation(Required=false)]
                public string ObjectType { get; set; }

                /// <summary>
                /// <para>测试对象引用类型。current_object 表示当前对象，agent_snapshot 表示指定版本的智能体快照。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>current_object</para>
                /// </summary>
                [NameInMap("RefType")]
                [Validation(Required=false)]
                public string RefType { get; set; }

                /// <summary>
                /// <para>修订版本。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Revision")]
                [Validation(Required=false)]
                public long? Revision { get; set; }

                /// <summary>
                /// <para>为当前对象的新消息选择模块（含子模块）或功能，可提交预期功能修订。服务在受理时固定范围，执行仍需授权。</para>
                /// </summary>
                [NameInMap("Selection")]
                [Validation(Required=false)]
                public StartSessionRunRequestResourcesTestObjectRefsSelection Selection { get; set; }
                public class StartSessionRunRequestResourcesTestObjectRefsSelection : TeaModel {
                    /// <summary>
                    /// <para>Mode 为 features 时使用。传入所选功能点的 ID 列表。</para>
                    /// </summary>
                    [NameInMap("FeatureIds")]
                    [Validation(Required=false)]
                    public List<string> FeatureIds { get; set; }

                    [NameInMap("FeatureRevisions")]
                    [Validation(Required=false)]
                    public List<StartSessionRunRequestResourcesTestObjectRefsSelectionFeatureRevisions> FeatureRevisions { get; set; }
                    public class StartSessionRunRequestResourcesTestObjectRefsSelectionFeatureRevisions : TeaModel {
                        /// <summary>
                        /// <para>每个 FeatureRevisions 条目必填。填写要校验修订号的功能点 ID。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>124f1851-aa33-5046-9089-7cbf1149338e</para>
                        /// </summary>
                        [NameInMap("FeatureId")]
                        [Validation(Required=false)]
                        public string FeatureId { get; set; }

                        /// <summary>
                        /// <para>每个 FeatureRevisions 条目必填。填写预期的功能点修订号。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("Revision")]
                        [Validation(Required=false)]
                        public long? Revision { get; set; }

                    }

                    /// <summary>
                    /// <para>提交 Selection 时必填。modules 按模块选择，features 按功能点选择。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>modules</para>
                    /// </summary>
                    [NameInMap("Mode")]
                    [Validation(Required=false)]
                    public string Mode { get; set; }

                    /// <summary>
                    /// <para>Mode 为 modules 时使用。传入所选模块的 ID 列表。</para>
                    /// </summary>
                    [NameInMap("ModuleIds")]
                    [Validation(Required=false)]
                    public List<string> ModuleIds { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>与 Message 恰选一项，依据 GetSession 或 STATE_SNAPSHOT 的 PendingInterrupt 回复，使用新的 RunId。</para>
        /// </summary>
        [NameInMap("Resume")]
        [Validation(Required=false)]
        public StartSessionRunRequestResume Resume { get; set; }
        public class StartSessionRunRequestResume : TeaModel {
            /// <summary>
            /// <para>复制当前 PendingInterrupt.InterruptId。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>13d81395-d3b1-5966-828e-a579284fe723</para>
            /// </summary>
            [NameInMap("InterruptId")]
            [Validation(Required=false)]
            public string InterruptId { get; set; }

            /// <summary>
            /// <para>用户按当前 AnswerSchema 提供的答案。保留任意 JSON 键和值。</para>
            /// </summary>
            [NameInMap("Payload")]
            [Validation(Required=false)]
            public Dictionary<string, object> Payload { get; set; }

            /// <summary>
            /// <para>resolved 时须传符合 AnswerSchema 的 Payload。cancelled 时省略 Payload。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>resolved</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>原样复制 PendingInterrupt.TargetTaskRef，包括其 SessionId（若有）。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("TargetTaskRef")]
            [Validation(Required=false)]
            public StartSessionRunRequestResumeTargetTaskRef TargetTaskRef { get; set; }
            public class StartSessionRunRequestResumeTargetTaskRef : TeaModel {
                /// <summary>
                /// <para>业务任务 ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>63921e09-38ec-515f-b50f-7c914f1f10e0</para>
                /// </summary>
                [NameInMap("BusinessTaskId")]
                [Validation(Required=false)]
                public string BusinessTaskId { get; set; }

                /// <summary>
                /// <para>所引用资源的标识，须与引用类型匹配。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>124f1851-aa33-5046-9089-7cbf1149338e</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>会话 ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>b2a5b118-684c-513f-80c0-5265081790a8</para>
                /// </summary>
                [NameInMap("SessionId")]
                [Validation(Required=false)]
                public string SessionId { get; set; }

                /// <summary>
                /// <para>类型。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>conversation_task</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>调用方为一轮生成并保存的 UUID。按该轮查询、取消或重试时复用。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>51c15571-98e4-432f-879a-b9a6dd7af590</para>
        /// </summary>
        [NameInMap("RunId")]
        [Validation(Required=false)]
        public string RunId { get; set; }

        /// <summary>
        /// <para>CreateSession 返回的 Data.SessionId。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>65b027f1-b896-4ca8-aabb-0c97be3592df</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>从授权工作空间配置或 ListWorkspaces 取得的 UUID。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10508330-906a-4b02-94e8-665fe94085a1</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
