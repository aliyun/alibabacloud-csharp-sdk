// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.IaCService20210806.Models
{
    public class UpdateParameterSetAttributeRequest : TeaModel {
        /// <summary>
        /// <para>The description of the parameter set. The maximum length is 1,024 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is parameterSet</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the parameter set. The maximum length is 128 characters.</para>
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
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;,&quot;vpcId&quot;:&quot;vpc-bp145sc90s26q0qbkfb6i&quot;,&quot;functionName&quot;:&quot;filemgr-cn-hangzhou-063fd4aead&quot;,&quot;mountPointsServerAddr&quot;:&quot;063fd4aead-dex50.cn-hangzhou.nas.aliyuncs.com&quot;}</para>
        /// </summary>
        [NameInMap("parameters")]
        [Validation(Required=false)]
        public List<UpdateParameterSetAttributeRequestParameters> Parameters { get; set; }
        public class UpdateParameterSetAttributeRequestParameters : TeaModel {
            /// <summary>
            /// <para>The description of the parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>workspace api monitor update test</para>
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
            /// <para>Specifies whether the parameter is a secret parameter. Secret parameters are hidden in API responses and the console, and are stored in an encrypted manner.</para>
            /// </summary>
            [NameInMap("secret")]
            [Validation(Required=false)]
            public bool? Secret { get; set; }

            /// <summary>
            /// <para>The status of the parameter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>HAS_VALUE: A specific value is defined. This is the default value.</description></item>
            /// <item><description>EXPLICIT_NULL: The value is explicitly set to null.</description></item>
            /// </list>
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
            /// <para>The value of the parameter. For complex types, use a JSON string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-zhangjiakou</para>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
