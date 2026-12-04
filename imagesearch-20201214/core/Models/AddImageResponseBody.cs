// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ImageSearch20201214.Models
{
    public class AddImageResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// <list type="bullet">
        /// <item><description>0: The request is successful.</description></item>
        /// <item><description>Non-zero: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// <remarks>
        /// <para>No data is returned for a successful request. An error message is returned for a failed request.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The category prediction and subject identification results.</para>
        /// </summary>
        [NameInMap("PicInfo")]
        [Validation(Required=false)]
        public AddImageResponseBodyPicInfo PicInfo { get; set; }
        public class AddImageResponseBodyPicInfo : TeaModel {
            /// <summary>
            /// <para>All categories supported by the system.</para>
            /// </summary>
            [NameInMap("AllCategories")]
            [Validation(Required=false)]
            public List<AddImageResponseBodyPicInfoAllCategories> AllCategories { get; set; }
            public class AddImageResponseBodyPicInfoAllCategories : TeaModel {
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
                /// <para>Other</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The category prediction result. If a category is specified in the request, the specified category is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>88888888</para>
            /// </summary>
            [NameInMap("CategoryId")]
            [Validation(Required=false)]
            public int? CategoryId { get; set; }

            /// <summary>
            /// <para>The collection of subject identification results.</para>
            /// <remarks>
            /// <para>You must upgrade the SDK to V3.1.1 or later to use this parameter.</para>
            /// </remarks>
            /// </summary>
            [NameInMap("MultiRegion")]
            [Validation(Required=false)]
            public List<AddImageResponseBodyPicInfoMultiRegion> MultiRegion { get; set; }
            public class AddImageResponseBodyPicInfoMultiRegion : TeaModel {
                /// <summary>
                /// <para>The subject identification result. The subject area of the image. The format is x1,x2,y1,y2, where x1,y1 specifies the upper-left corner and x2,y2 specifies the lower-right corner. If a subject area is specified in the request, the specified subject area is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>94,691,206,650</para>
                /// </summary>
                [NameInMap("Region")]
                [Validation(Required=false)]
                public string Region { get; set; }

            }

            /// <summary>
            /// <para>The subject identification result. The subject area of the image. The format is <c>x1,x2,y1,y2</c>, where <c>x1,y1</c> specifies the upper-left corner and <c>x2,y2</c> specifies the lower-right corner. If a subject area is specified in the request, the specified subject area is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>94,691,206,650</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E0845DE6-52AF-4B50-9F15-51ED4044E6AB</para>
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
