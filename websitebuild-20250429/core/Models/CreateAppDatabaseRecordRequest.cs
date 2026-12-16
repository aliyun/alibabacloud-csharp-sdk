// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class CreateAppDatabaseRecordRequest : TeaModel {
        /// <summary>
        /// <para>The business ID of the target site. Use a site that is managed by the current account and initialized with the standard CMS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261215090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The idempotency token used to identify a specific creation request. Keep the token and request content unchanged when you retry the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>catalog-001-create-01</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The record to be created. The keys are writable column names, and the values must match the data types of the columns. To add a product, you must provide the title and slug.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;title&quot;:&quot;Recycled paper bag&quot;,&quot;slug&quot;:&quot;paper-bag&quot;,&quot;status&quot;:&quot;draft&quot;}</para>
        /// </summary>
        [NameInMap("Record")]
        [Validation(Required=false)]
        public Dictionary<string, object> Record { get; set; }

        /// <summary>
        /// <para>The name of the site content table. Use lowercase table names. The valid values depend on the operation. For example, products represents product data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>products</para>
        /// </summary>
        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
