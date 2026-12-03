// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.IaCService20210806.Models
{
    public class CreateParameterSetRequest : TeaModel {
        /// <summary>
        /// <para>The client token used to ensure request idempotence. Format: [0-9a-zA-Z-]{1,64}. We recommend that you use a UUID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a65451293e64979ba7a4b573950217fe</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The description of the parameter set. The description can be up to 1,024 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is parameterSet</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the parameter set. The name can be up to 128 characters in length and can contain letters, digits, hyphens (-), and underscores (_). The name cannot start with aliyun, acs, alibaba, alicloud, or oos.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The list of parameters.</para>
        /// </summary>
        [NameInMap("parameters")]
        [Validation(Required=false)]
        public List<CreateParameterSetRequestParameters> Parameters { get; set; }
        public class CreateParameterSetRequestParameters : TeaModel {
            /// <summary>
            /// <para>The description of the parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>preprod OpenPI Paimon training; CPU head + A10 worker; official workerType CPU with gpuSpec</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The name of the parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>region</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Specifies whether the parameter is confidential. Confidential parameters are hidden in API responses and the console, and are encrypted for storage.</para>
            /// </summary>
            [NameInMap("secret")]
            [Validation(Required=false)]
            public bool? Secret { get; set; }

            /// <summary>
            /// <para>The status of the parameter. Valid values:</para>
            /// <para>HAS_VALUE: A specific value is defined. This is the default value.</para>
            /// <para>EXPLICIT_NULL: The value is explicitly set to null.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HAS_VALUE</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The type of the parameter. Valid values: string, number, bool, map(string), and list(string).</para>
            /// 
            /// <b>Example:</b>
            /// <para>string</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The value of the parameter. For nested lists or maps, submit the value as a JSON string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
