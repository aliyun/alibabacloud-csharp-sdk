// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ListSourceModelsResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of SourceModels returned in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("count")]
        [Validation(Required=false)]
        public long? Count { get; set; }

        /// <summary>
        /// <para>The list of models on the current page, sorted in descending order by last modified time. If no matching results are found or the page number is out of bounds, an empty array [] is returned.</para>
        /// </summary>
        [NameInMap("sourceModels")]
        [Validation(Required=false)]
        public List<ListSourceModelsResponseBodySourceModels> SourceModels { get; set; }
        public class ListSourceModelsResponseBodySourceModels : TeaModel {
            /// <summary>
            /// <para>The creation time of the SourceModel. It is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1786083942</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The last modified time of the SourceModel. It is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1786087542</para>
            /// </summary>
            [NameInMap("lastModifyTime")]
            [Validation(Required=false)]
            public long? LastModifyTime { get; set; }

            /// <summary>
            /// <para>The basic information of the project.</para>
            /// </summary>
            [NameInMap("project")]
            [Validation(Required=false)]
            public ListSourceModelsResponseBodySourceModelsProject Project { get; set; }
            public class ListSourceModelsResponseBodySourceModelsProject : TeaModel {
                /// <summary>
                /// <para>The description of the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>production logs</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The name of the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-project</para>
                /// </summary>
                [NameInMap("projectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

                /// <summary>
                /// <para>The region ID of the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("regionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

            }

        }

        /// <summary>
        /// <para>The total number of SourceModels that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
