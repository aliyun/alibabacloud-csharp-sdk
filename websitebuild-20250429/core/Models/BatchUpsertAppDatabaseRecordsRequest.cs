// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BatchUpsertAppDatabaseRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The business ID of the target site. Specify a site that the current account has permissions to manage and for which the standard CMS is initialized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261215090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The key used to determine whether a record already exists. Use external_sync_key for products, articles, cases, blogs, and media, type_slug for categories, and relation_edge for content associations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>external_sync_key</para>
        /// </summary>
        [NameInMap("ConflictKey")]
        [Validation(Required=false)]
        public string ConflictKey { get; set; }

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
        /// <para>The action to take when an active record is matched. require_revision updates the record based on the version, and skip skips existing versioned records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>require_revision</para>
        /// </summary>
        [NameInMap("OnExisting")]
        [Validation(Required=false)]
        public string OnExisting { get; set; }

        /// <summary>
        /// <para>Each element represents a record and contains the fields that correspond to the conflict key. To update an existing versioned record that matches the conflict key, specify ExpectedRevision in the element.</para>
        /// </summary>
        [NameInMap("Records")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Records { get; set; }

        /// <summary>
        /// <para>The name of the site content table. Use lowercase letters for the table name. The valid values depend on the operation. For example, products refers to products.</para>
        /// 
        /// <b>Example:</b>
        /// <para>products</para>
        /// </summary>
        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
