// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ImageSearch20201214.Models
{
    public class SearchImageByNameResponseBody : TeaModel {
        /// <summary>
        /// <para>The description information of all returned products.</para>
        /// </summary>
        [NameInMap("Auctions")]
        [Validation(Required=false)]
        public List<SearchImageByNameResponseBodyAuctions> Auctions { get; set; }
        public class SearchImageByNameResponseBodyAuctions : TeaModel {
            /// <summary>
            /// <para>The image category.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("CategoryId")]
            [Validation(Required=false)]
            public int? CategoryId { get; set; }

            /// <summary>
            /// <para>The custom content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zidingyi</para>
            /// </summary>
            [NameInMap("CustomContent")]
            [Validation(Required=false)]
            public string CustomContent { get; set; }

            /// <summary>
            /// <para>The integer attribute.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("IntAttr")]
            [Validation(Required=false)]
            public int? IntAttr { get; set; }

            /// <summary>
            /// <para>The integer attribute.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("IntAttr2")]
            [Validation(Required=false)]
            public int? IntAttr2 { get; set; }

            /// <summary>
            /// <para>The integer attribute. You can use this attribute to filter data during queries. This field is returned in the response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IntAttr3")]
            [Validation(Required=false)]
            public int? IntAttr3 { get; set; }

            /// <summary>
            /// <para>The integer attribute. You can use this attribute to filter data during queries. This field is returned in the response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IntAttr4")]
            [Validation(Required=false)]
            public int? IntAttr4 { get; set; }

            /// <summary>
            /// <para>The image name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2092061_1.jpg</para>
            /// </summary>
            [NameInMap("PicName")]
            [Validation(Required=false)]
            public string PicName { get; set; }

            /// <summary>
            /// <para>The product ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2092061_1</para>
            /// </summary>
            [NameInMap("ProductId")]
            [Validation(Required=false)]
            public string ProductId { get; set; }

            /// <summary>
            /// <para>The image similarity score. Valid values: 0 to 1.</para>
            /// <remarks>
            /// <para>To use this parameter, upgrade the instance to V3.1.1 or later.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Score")]
            [Validation(Required=false)]
            public float? Score { get; set; }

            /// <summary>
            /// <para>The system scoring information.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description><b>[Deprecated]</b> Use the Score parameter instead.</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>SortExprValues is a semicolon-separated tuple. The first value indicates the relevance score of the image. A larger value indicates a higher relevance to the queried image. This varies based on the algorithm model.</description></item>
            /// <item><description>When the category is 0 to 2, the value range of SortExprValues is 0 to 7.33136443711219e+24.</description></item>
            /// <item><description>When the category is other values, the value range of SortExprValues is 0 to 5.37633353624177e+24. The score reaches the maximum value when two images are identical.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>5.37633353624177e+24;0</para>
            /// </summary>
            [NameInMap("SortExprValues")]
            [Validation(Required=false)]
            public string SortExprValues { get; set; }

            /// <summary>
            /// <para>The string attribute.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ss</para>
            /// </summary>
            [NameInMap("StrAttr")]
            [Validation(Required=false)]
            public string StrAttr { get; set; }

            /// <summary>
            /// <para>The string attribute.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("StrAttr2")]
            [Validation(Required=false)]
            public string StrAttr2 { get; set; }

            /// <summary>
            /// <para>The string attribute, which can be up to 128 characters in length. You can use this attribute to filter data during queries. This field is returned in the response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("StrAttr3")]
            [Validation(Required=false)]
            public string StrAttr3 { get; set; }

            /// <summary>
            /// <para>The string attribute, which can be up to 128 characters in length. You can use this attribute to filter data during queries. This field is returned in the response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("StrAttr4")]
            [Validation(Required=false)]
            public string StrAttr4 { get; set; }

        }

        /// <summary>
        /// <para>The error code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Success.</description></item>
        /// <item><description>Non-zero: Failure.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>The summary of the search results.</para>
        /// </summary>
        [NameInMap("Head")]
        [Validation(Required=false)]
        public SearchImageByNameResponseBodyHead Head { get; set; }
        public class SearchImageByNameResponseBodyHead : TeaModel {
            /// <summary>
            /// <para>The number of returned results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("DocsFound")]
            [Validation(Required=false)]
            public int? DocsFound { get; set; }

            /// <summary>
            /// <para>The number of matched results in the instance.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description><b>[Deprecated]</b></description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>10000</para>
            /// </summary>
            [NameInMap("DocsReturn")]
            [Validation(Required=false)]
            public int? DocsReturn { get; set; }

            /// <summary>
            /// <para>The search duration, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>95</para>
            /// </summary>
            [NameInMap("SearchTime")]
            [Validation(Required=false)]
            public int? SearchTime { get; set; }

        }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

        /// <summary>
        /// <para>The information such as the category prediction and subject identification results.</para>
        /// </summary>
        [NameInMap("PicInfo")]
        [Validation(Required=false)]
        public SearchImageByNameResponseBodyPicInfo PicInfo { get; set; }
        public class SearchImageByNameResponseBodyPicInfo : TeaModel {
            /// <summary>
            /// <para>All category information supported by the system.</para>
            /// </summary>
            [NameInMap("AllCategories")]
            [Validation(Required=false)]
            public List<SearchImageByNameResponseBodyPicInfoAllCategories> AllCategories { get; set; }
            public class SearchImageByNameResponseBodyPicInfoAllCategories : TeaModel {
                /// <summary>
                /// <para>The category ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>88888888</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public int? Id { get; set; }

                /// <summary>
                /// <para>The category name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>other</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The category prediction result.
            /// If a category is specified in the request, the specified category is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("CategoryId")]
            [Validation(Required=false)]
            public int? CategoryId { get; set; }

            /// <summary>
            /// <para>The subject identification set.</para>
            /// </summary>
            [NameInMap("MultiRegion")]
            [Validation(Required=false)]
            public List<SearchImageByNameResponseBodyPicInfoMultiRegion> MultiRegion { get; set; }
            public class SearchImageByNameResponseBodyPicInfoMultiRegion : TeaModel {
                /// <summary>
                /// <para>The subject identification result.
                /// The subject area of the image, in the format of x1,x2,y1,y2. x1,y1 represents the upper-left corner, and x2,y2 represents the lower-right corner. If a subject area is specified in the request, the specified subject area is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>280,486,232,351</para>
                /// </summary>
                [NameInMap("Region")]
                [Validation(Required=false)]
                public string Region { get; set; }

            }

            /// <summary>
            /// <para>The subject identification result.
            /// The subject area of the image, in the format of x1,x2,y1,y2. x1,y1 represents the upper-left corner, and x2,y2 represents the lower-right corner. If a subject area is specified in the request, the specified subject area is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>280,486,232,351</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>36C43E96-8F68-44AA-B1AF-B1F7AB94A6C1</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
