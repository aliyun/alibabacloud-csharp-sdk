// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class SaveAppProductAtomicResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SITE_ACCESS_DENIED</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The result of saving the product, its categories, and its specifications in a single transaction.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public SaveAppProductAtomicResponseBodyData Data { get; set; }
        public class SaveAppProductAtomicResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether a record was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Created")]
            [Validation(Required=false)]
            public bool? Created { get; set; }

            /// <summary>
            /// <para>The saved product main record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;id&quot;:&quot;c45ac3e8-e885-4b8f-91c9-b5b9a3103c21&quot;,&quot;title&quot;:&quot;Recycled paper bag&quot;,&quot;slug&quot;:&quot;paper-bag&quot;,&quot;status&quot;:&quot;draft&quot;,&quot;revision&quot;:3}</para>
            /// </summary>
            [NameInMap("Product")]
            [Validation(Required=false)]
            public Dictionary<string, object> Product { get; set; }

            /// <summary>
            /// <para>The product-category association records returned in this save operation.</para>
            /// </summary>
            [NameInMap("ProductCategoryLinks")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> ProductCategoryLinks { get; set; }

            /// <summary>
            /// <para>The SKU records returned in this save operation.</para>
            /// </summary>
            [NameInMap("ProductSkus")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> ProductSkus { get; set; }

            /// <summary>
            /// <para>The record version number after the operation is completed. You can use this version number for the next version check.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("Revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

        }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>No permissions to access the target site</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2BF206B1-8ACB-48D1-9578-3BEF56881FC9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. For batch operations, also check the processing result of each record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
