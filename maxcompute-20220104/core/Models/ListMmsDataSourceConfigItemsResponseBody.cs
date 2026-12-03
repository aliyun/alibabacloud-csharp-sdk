// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListMmsDataSourceConfigItemsResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<ListMmsDataSourceConfigItemsResponseBodyData> Data { get; set; }
        public class ListMmsDataSourceConfigItemsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The description of the configuration item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MaxCompute Default Project</para>
            /// </summary>
            [NameInMap("desc")]
            [Validation(Required=false)]
            public string Desc { get; set; }

            /// <summary>
            /// <para>The enumerated values for the configuration value.</para>
            /// </summary>
            [NameInMap("enums")]
            [Validation(Required=false)]
            public List<string> Enums { get; set; }

            /// <summary>
            /// <para>The configuration group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>group.basic</para>
            /// </summary>
            [NameInMap("group")]
            [Validation(Required=false)]
            public string Group { get; set; }

            /// <summary>
            /// <para>The key of the configuration item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mc.default.project</para>
            /// </summary>
            [NameInMap("key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The name of the configuration item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MaxCompute Default Project</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The sample value of the configuration item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>project</para>
            /// </summary>
            [NameInMap("placeHolder")]
            [Validation(Required=false)]
            public string PlaceHolder { get; set; }

            /// <summary>
            /// <para>Indicates whether the configuration item is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("required")]
            [Validation(Required=false)]
            public bool? Required { get; set; }

            /// <summary>
            /// <para>The child configuration items.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;false&quot;:[{&quot;key&quot;:&quot;azure.auth.method&quot;,&quot;type&quot;:&quot;string&quot;,&quot;required&quot;:true,&quot;enums&quot;:[&quot;SAS&quot;,&quot;Service Principal&quot;]}]}</para>
            /// </summary>
            [NameInMap("subItems")]
            [Validation(Required=false)]
            public Dictionary<string, object> SubItems { get; set; }

            /// <summary>
            /// <para>The specific file type when the type is file, such as .keytab.</para>
            /// 
            /// <b>Example:</b>
            /// <para>.keytab</para>
            /// </summary>
            [NameInMap("subType")]
            [Validation(Required=false)]
            public string SubType { get; set; }

            /// <summary>
            /// <para>The data type of the configuration item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>STRING</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The configuration value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>p1=1/p2=abc</para>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public object Value { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>688003E1-D1B4-5468-957E-2FFB3AC8D79B</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
