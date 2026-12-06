// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListSchemasResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of schemas on the current page and the pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListSchemasResponseBodyData Data { get; set; }
        public class ListSchemasResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The pagination cursor for the next page. An empty value indicates that there are no more pages for the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_next_marker</para>
            /// </summary>
            [NameInMap("marker")]
            [Validation(Required=false)]
            public string Marker { get; set; }

            /// <summary>
            /// <para>The number of entries returned on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("maxItem")]
            [Validation(Required=false)]
            public int? MaxItem { get; set; }

            /// <summary>
            /// <para>The list of schemas on the current page.</para>
            /// </summary>
            [NameInMap("schemas")]
            [Validation(Required=false)]
            public List<ListSchemasResponseBodyDataSchemas> Schemas { get; set; }
            public class ListSchemasResponseBodyDataSchemas : TeaModel {
                /// <summary>
                /// <para>The comment of the schema.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Schema containing sample data</para>
                /// </summary>
                [NameInMap("comment")]
                [Validation(Required=false)]
                public string Comment { get; set; }

                /// <summary>
                /// <para>The creation time of the schema. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1793520000000</para>
                /// </summary>
                [NameInMap("creationTime")]
                [Validation(Required=false)]
                public long? CreationTime { get; set; }

                /// <summary>
                /// <para>The last modification time of the schema. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1793520000000</para>
                /// </summary>
                [NameInMap("modifiedTime")]
                [Validation(Required=false)]
                public long? ModifiedTime { get; set; }

                /// <summary>
                /// <para>The name of the schema.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_schema</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The account identifier of the object owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567890123456</para>
                /// </summary>
                [NameInMap("owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The name of the target MaxCompute project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_project</para>
                /// </summary>
                [NameInMap("projectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

                /// <summary>
                /// <para>The type of the schema.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MANAGED</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request. You can use the request ID to query request logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
