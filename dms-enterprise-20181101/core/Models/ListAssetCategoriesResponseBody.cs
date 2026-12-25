// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListAssetCategoriesResponseBody : TeaModel {
        /// <summary>
        /// <para>The folder tree (up to 4 levels).</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListAssetCategoriesResponseBodyData> Data { get; set; }
        public class ListAssetCategoriesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of subfolders.</para>
            /// </summary>
            [NameInMap("Children")]
            [Validation(Required=false)]
            public List<ListAssetCategoriesResponseBodyDataChildren> Children { get; set; }
            public class ListAssetCategoriesResponseBodyDataChildren : TeaModel {
                /// <summary>
                /// <para>The list of subfolders.</para>
                /// </summary>
                [NameInMap("Children")]
                [Validation(Required=false)]
                public List<ListAssetCategoriesResponseBodyDataChildrenChildren> Children { get; set; }
                public class ListAssetCategoriesResponseBodyDataChildrenChildren : TeaModel {
                    /// <summary>
                    /// <para>The list of subfolders.</para>
                    /// </summary>
                    [NameInMap("Children")]
                    [Validation(Required=false)]
                    public List<ListAssetCategoriesResponseBodyDataChildrenChildrenChildren> Children { get; set; }
                    public class ListAssetCategoriesResponseBodyDataChildrenChildrenChildren : TeaModel {
                        /// <summary>
                        /// <para>The level relative to the query starting point (starting from 1).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("Depth")]
                        [Validation(Required=false)]
                        public int? Depth { get; set; }

                        /// <summary>
                        /// <para>The folder description.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>tf-testacccn-hangzhou-name691-update</para>
                        /// </summary>
                        [NameInMap("Description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <para>The folder ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>526524</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public long? Id { get; set; }

                        /// <summary>
                        /// <para>The folder name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ai-popapi-test-idor-template</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The folder path from the query starting point.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>/</para>
                        /// </summary>
                        [NameInMap("Path")]
                        [Validation(Required=false)]
                        public string Path { get; set; }

                    }

                    /// <summary>
                    /// <para>The level relative to the query starting point (starting from 1).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("Depth")]
                    [Validation(Required=false)]
                    public int? Depth { get; set; }

                    /// <summary>
                    /// <para>The folder description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Downloading (round 1/2880)</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The folder ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>526523</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The folder name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Intelligent Decision Vehicle Control</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The folder path from the query starting point.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>${path}</para>
                    /// </summary>
                    [NameInMap("Path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                }

                /// <summary>
                /// <para>The level relative to the query starting point (starting from 1).</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Depth")]
                [Validation(Required=false)]
                public int? Depth { get; set; }

                /// <summary>
                /// <para>The folder description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tf-testacccn-hangzhou-name531</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The folder ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>526525</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The folder name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>datasphere_dh_ods</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The folder path from the query starting point.</para>
                /// 
                /// <b>Example:</b>
                /// <para>bastionhost-cn-m7r1reel603</para>
                /// </summary>
                [NameInMap("Path")]
                [Validation(Required=false)]
                public string Path { get; set; }

            }

            /// <summary>
            /// <para>The level relative to the query starting point (starting from 1).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Depth")]
            [Validation(Required=false)]
            public int? Depth { get; set; }

            /// <summary>
            /// <para>The folder description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The folder ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>526524</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The folder name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>workspace-xxxx</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The folder path from the query starting point.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/sandbox-prod/b/4/3081</para>
            /// </summary>
            [NameInMap("Path")]
            [Validation(Required=false)]
            public string Path { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>0C1CB646-1DE4-4AD0-B4A4-7D47DD52E931</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request is successful.</description></item>
        /// <item><description><b>false</b>: The request fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
