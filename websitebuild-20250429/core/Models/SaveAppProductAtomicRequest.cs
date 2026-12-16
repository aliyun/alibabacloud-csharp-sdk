// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class SaveAppProductAtomicRequest : TeaModel {
        /// <summary>
        /// <para>The business ID of the target site. Use a site that the current account has permissions to manage and that has the standard CMS initialized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261215090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The list of product category UUIDs to associate.</para>
        /// </summary>
        [NameInMap("CategoryIds")]
        [Validation(Required=false)]
        public List<string> CategoryIds { get; set; }

        /// <summary>
        /// <para>The idempotency token used to identify a specific creation request. Keep the token and request content unchanged during retries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>catalog-001-create-01</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Required when modifying a versioned record. Use the revision returned when reading the record. If a version conflict occurs, re-read the record first.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("ExpectedRevision")]
        [Validation(Required=false)]
        public long? ExpectedRevision { get; set; }

        /// <summary>
        /// <para>The synchronization identifier of the product in an external system. This identifier is used for subsequent lookups by business key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>catalog-001</para>
        /// </summary>
        [NameInMap("ExternalSyncKey")]
        [Validation(Required=false)]
        public string ExternalSyncKey { get; set; }

        /// <summary>
        /// <para>The writable fields of the product main record. Provide at least the title and slug when creating a product.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;title&quot;:&quot;Recycled paper bag&quot;,&quot;slug&quot;:&quot;paper-bag&quot;,&quot;status&quot;:&quot;draft&quot;}</para>
        /// </summary>
        [NameInMap("Product")]
        [Validation(Required=false)]
        public Dictionary<string, object> Product { get; set; }

        /// <summary>
        /// <para>The UUID of the product to update. Provide this parameter along with ExpectedRevision when updating a product. Omit both parameters when creating a product.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c45ac3e8-e885-4b8f-91c9-b5b9a3103c21</para>
        /// </summary>
        [NameInMap("ProductId")]
        [Validation(Required=false)]
        public string ProductId { get; set; }

        /// <summary>
        /// <para>The product specification details. Each object describes a SKU and uses fields such as sku_code, spec_key, and price.</para>
        /// </summary>
        [NameInMap("Skus")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Skus { get; set; }

        /// <summary>
        /// <para>The child synchronization mode. Set to patch_children for partial updates or replace_children for full replacement. Provide all child items when performing a full replacement.</para>
        /// 
        /// <b>Example:</b>
        /// <para>patch_children</para>
        /// </summary>
        [NameInMap("SyncMode")]
        [Validation(Required=false)]
        public string SyncMode { get; set; }

    }

}
