// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class TaskScenarioRouting : TeaModel {
        /// <summary>
        /// <para>The fallback model. This field is required when routing by task scenario. The system automatically binds it to the internal other option.</para>
        /// </summary>
        [NameInMap("fallbackModel")]
        [Validation(Required=false)]
        public TaskScenarioRoutingFallbackModel FallbackModel { get; set; }
        public class TaskScenarioRoutingFallbackModel : TeaModel {
            /// <summary>
            /// <para>The model name. This field is required when a target is specified. For Bring Your Own Key (BYOK), enter the model name in the service. For system targets, enter the systemModelName from the catalog.</para>
            /// 
            /// <b>Example:</b>
            /// <para>system/qwen-economy</para>
            /// </summary>
            [NameInMap("modelName")]
            [Validation(Required=false)]
            public string ModelName { get; set; }

            /// <summary>
            /// <para>The provider. For system targets, set this parameter to aigw-system-default and specify the system alias in modelName. The alias is resolved to the actual execution model during publishing. Specify either this parameter or serviceId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aigw-system-default</para>
            /// </summary>
            [NameInMap("provider")]
            [Validation(Required=false)]
            public string Provider { get; set; }

            /// <summary>
            /// <para>The ID of the AI service to which the BYOK model belongs. Specify either this parameter or provider.</para>
            /// 
            /// <b>Example:</b>
            /// <para>svc-0123456789abcdef0123</para>
            /// </summary>
            [NameInMap("serviceId")]
            [Validation(Required=false)]
            public string ServiceId { get; set; }

        }

        /// <summary>
        /// <para>The custom categories for task scenario-based routing. Specify 1 to 10 categories.</para>
        /// </summary>
        [NameInMap("scenarios")]
        [Validation(Required=false)]
        public List<TaskScenarioRoutingScenarios> Scenarios { get; set; }
        public class TaskScenarioRoutingScenarios : TeaModel {
            /// <summary>
            /// <para>The category code. This field is required. The code must be 1 to 20 characters in length and cannot be the reserved value other.</para>
            /// 
            /// <b>Example:</b>
            /// <para>refund</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The category description. This field is required. The description must be 1 to 100 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Apply for a refund, return items, or check refund progress</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The target execution model bound to the custom category. This field is required.</para>
            /// </summary>
            [NameInMap("target")]
            [Validation(Required=false)]
            public TaskScenarioRoutingScenariosTarget Target { get; set; }
            public class TaskScenarioRoutingScenariosTarget : TeaModel {
                /// <summary>
                /// <para>The model name. This field is required when a target is specified. For Bring Your Own Key (BYOK), enter the model name in the service. For system targets, enter the systemModelName from the catalog.</para>
                /// 
                /// <b>Example:</b>
                /// <para>system/qwen-economy</para>
                /// </summary>
                [NameInMap("modelName")]
                [Validation(Required=false)]
                public string ModelName { get; set; }

                /// <summary>
                /// <para>The provider. For system targets, set this parameter to aigw-system-default and specify the system alias in modelName. The alias is resolved to the actual execution model during publishing. Specify either this parameter or serviceId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>aigw-system-default</para>
                /// </summary>
                [NameInMap("provider")]
                [Validation(Required=false)]
                public string Provider { get; set; }

                /// <summary>
                /// <para>The ID of the AI service to which the BYOK model belongs. Specify either this parameter or provider.</para>
                /// 
                /// <b>Example:</b>
                /// <para>svc-0123456789abcdef0123</para>
                /// </summary>
                [NameInMap("serviceId")]
                [Validation(Required=false)]
                public string ServiceId { get; set; }

            }

        }

    }

}
