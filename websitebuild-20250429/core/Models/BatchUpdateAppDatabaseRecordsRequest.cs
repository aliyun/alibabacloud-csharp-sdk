// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BatchUpdateAppDatabaseRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The business ID of the target site. Specify a site that the current account has permissions to manage and that has standard CMS initialized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261215090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The mapping from primary keys to expected versions.</para>
        /// </summary>
        [NameInMap("ExpectedRevisions")]
        [Validation(Required=false)]
        public Dictionary<string, long?> ExpectedRevisions { get; set; }

        /// <summary>
        /// <para>The filter conditions in JSON format. This parameter is mutually exclusive with ids. All matched records are updated.</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Filters { get; set; }

        /// <summary>
        /// <para>The primary keys of the records to update. This parameter is mutually exclusive with filters.</para>
        /// </summary>
        [NameInMap("Ids")]
        [Validation(Required=false)]
        public List<string> Ids { get; set; }

        /// <summary>
        /// <para>The maximum number of records to process in this request. Maximum value: 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("Limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>The unified update payload in JSON format. The fields must be included in the write whitelist.</para>
        /// </summary>
        [NameInMap("Patch")]
        [Validation(Required=false)]
        public Dictionary<string, object> Patch { get; set; }

        /// <summary>
        /// <para>The name of the site content table. Use lowercase letters for the table name. The valid values depend on the operation. For example, products indicates commodities.</para>
        /// 
        /// <b>Example:</b>
        /// <para>products</para>
        /// </summary>
        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
