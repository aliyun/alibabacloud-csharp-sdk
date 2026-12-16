// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BatchUpdateAppDatabaseRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The business ID of the target site. Specify a site that the current account has permissions to manage and for which standard CMS is initialized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261215090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The mapping of record UUIDs to expected version numbers. When updating versioned records by using Ids, you must provide a version for each record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;c45ac3e8-e885-4b8f-91c9-b5b9a3103c21&quot;:2}</para>
        /// </summary>
        [NameInMap("ExpectedRevisions")]
        [Validation(Required=false)]
        public Dictionary<string, long?> ExpectedRevisions { get; set; }

        /// <summary>
        /// <para>Used only to clear placeholder data. Only one condition is allowed: is_sample equals true. In this case, set is_deleted to true in Patch and omit Ids.</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Filters { get; set; }

        /// <summary>
        /// <para>The UUIDs of the records to be updated. This parameter is mutually exclusive with Filters.</para>
        /// </summary>
        [NameInMap("Ids")]
        [Validation(Required=false)]
        public List<string> Ids { get; set; }

        /// <summary>
        /// <para>The maximum number of records to process in this request. The maximum value is 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("Limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>Contains only the writable columns to be modified. Fields not specified retain their original values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;title&quot;:&quot;Thickened recycled paper bag&quot;}</para>
        /// </summary>
        [NameInMap("Patch")]
        [Validation(Required=false)]
        public Dictionary<string, object> Patch { get; set; }

        /// <summary>
        /// <para>The name of the site content table in lowercase. The valid values depend on the operation. For example, products indicates commodities.</para>
        /// 
        /// <b>Example:</b>
        /// <para>products</para>
        /// </summary>
        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
