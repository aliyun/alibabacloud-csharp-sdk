// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ListAiToolsResponse : TeaModel {
        [NameInMap("headers")]
        [Validation(Required=false)]
        public Dictionary<string, string> Headers { get; set; }

        [NameInMap("statusCode")]
        [Validation(Required=false)]
        public int? StatusCode { get; set; }

        [NameInMap("body")]
        [Validation(Required=false)]
        public List<ListAiToolsResponseBody> Body { get; set; }
        public class ListAiToolsResponseBody : TeaModel {
            /// <summary>
            /// <para>The tool fields.</para>
            /// </summary>
            [NameInMap("fields")]
            [Validation(Required=false)]
            public List<ListAiToolsResponseBodyFields> Fields { get; set; }
            public class ListAiToolsResponseBodyFields : TeaModel {
                /// <summary>
                /// <para>The field name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>name</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The optional values for the field.</para>
                /// </summary>
                [NameInMap("option")]
                [Validation(Required=false)]
                public List<string> Option { get; set; }

                /// <summary>
                /// <para>Specifies whether the field is required.</para>
                /// </summary>
                [NameInMap("required")]
                [Validation(Required=false)]
                public bool? Required { get; set; }

                /// <summary>
                /// <para>The field type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>string</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>Field sample</para>
                /// 
                /// <b>Example:</b>
                /// <para>name</para>
                /// </summary>
                [NameInMap("example")]
                [Validation(Required=false)]
                public string Example { get; set; }

                /// <summary>
                /// <para>The field description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>description</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

            }

            /// <summary>
            /// <para>The tool name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>uploadLog</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The tool description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123111</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

        }

    }

}
