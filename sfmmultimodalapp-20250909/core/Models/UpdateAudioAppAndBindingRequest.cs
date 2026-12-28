// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SfmMultiModalApp20250909.Models
{
    public class UpdateAudioAppAndBindingRequest : TeaModel {
        [NameInMap("AppId")]
        [Validation(Required=false)]
        public string AppId { get; set; }

        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        [NameInMap("ModelConfig")]
        [Validation(Required=false)]
        public UpdateAudioAppAndBindingRequestModelConfig ModelConfig { get; set; }
        public class UpdateAudioAppAndBindingRequestModelConfig : TeaModel {
            [NameInMap("AudioModel")]
            [Validation(Required=false)]
            public string AudioModel { get; set; }

            [NameInMap("FunctionCalling")]
            [Validation(Required=false)]
            public List<UpdateAudioAppAndBindingRequestModelConfigFunctionCalling> FunctionCalling { get; set; }
            public class UpdateAudioAppAndBindingRequestModelConfigFunctionCalling : TeaModel {
                [NameInMap("Function")]
                [Validation(Required=false)]
                public UpdateAudioAppAndBindingRequestModelConfigFunctionCallingFunction Function { get; set; }
                public class UpdateAudioAppAndBindingRequestModelConfigFunctionCallingFunction : TeaModel {
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    [NameInMap("Parameters")]
                    [Validation(Required=false)]
                    public UpdateAudioAppAndBindingRequestModelConfigFunctionCallingFunctionParameters Parameters { get; set; }
                    public class UpdateAudioAppAndBindingRequestModelConfigFunctionCallingFunctionParameters : TeaModel {
                        [NameInMap("Properties")]
                        [Validation(Required=false)]
                        public Dictionary<string, ModelConfigFunctionCallingFunctionParametersPropertiesValue> Properties { get; set; }

                        [NameInMap("Required")]
                        [Validation(Required=false)]
                        public List<string> Required { get; set; }

                    }

                }

            }

            [NameInMap("HistoryLimit")]
            [Validation(Required=false)]
            public int? HistoryLimit { get; set; }

            [NameInMap("Language")]
            [Validation(Required=false)]
            public string Language { get; set; }

            [NameInMap("McpServers")]
            [Validation(Required=false)]
            public List<UpdateAudioAppAndBindingRequestModelConfigMcpServers> McpServers { get; set; }
            public class UpdateAudioAppAndBindingRequestModelConfigMcpServers : TeaModel {
                [NameInMap("AllowedTools")]
                [Validation(Required=false)]
                public List<string> AllowedTools { get; set; }

                [NameInMap("Authorization")]
                [Validation(Required=false)]
                public string Authorization { get; set; }

                [NameInMap("Headers")]
                [Validation(Required=false)]
                public Dictionary<string, string> Headers { get; set; }

                [NameInMap("ServerLabel")]
                [Validation(Required=false)]
                public string ServerLabel { get; set; }

                [NameInMap("ServerUrl")]
                [Validation(Required=false)]
                public string ServerUrl { get; set; }

            }

            [NameInMap("OpenFunctionCalling")]
            [Validation(Required=false)]
            public bool? OpenFunctionCalling { get; set; }

            [NameInMap("OpenMcp")]
            [Validation(Required=false)]
            public bool? OpenMcp { get; set; }

            [NameInMap("OpenWebSearch")]
            [Validation(Required=false)]
            public bool? OpenWebSearch { get; set; }

            [NameInMap("UserPromptParams")]
            [Validation(Required=false)]
            public List<UpdateAudioAppAndBindingRequestModelConfigUserPromptParams> UserPromptParams { get; set; }
            public class UpdateAudioAppAndBindingRequestModelConfigUserPromptParams : TeaModel {
                [NameInMap("DefaultValue")]
                [Validation(Required=false)]
                public string DefaultValue { get; set; }

                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        [NameInMap("Prompt")]
        [Validation(Required=false)]
        public string Prompt { get; set; }

        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
