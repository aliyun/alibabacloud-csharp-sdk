// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class QueryAppDatabaseRecordsRequest : TeaModel {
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
        /// <para>The cursor object that consists of UpdatedAt and Id.</para>
        /// </summary>
        [NameInMap("Cursor")]
        [Validation(Required=false)]
        public Dictionary<string, object> Cursor { get; set; }

        /// <summary>
        /// <para>The array of filters.</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Filters { get; set; }

        /// <summary>
        /// <para>The array of relations to expand.</para>
        /// </summary>
        [NameInMap("Include")]
        [Validation(Required=false)]
        public List<string> Include { get; set; }

        /// <summary>
        /// <para>Specifies whether to include soft-deleted primary records. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IncludeDeleted")]
        [Validation(Required=false)]
        public bool? IncludeDeleted { get; set; }

        /// <summary>
        /// <para>Specifies whether to include soft-deleted child records when expanding associated data. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IncludeDeletedChildren")]
        [Validation(Required=false)]
        public bool? IncludeDeletedChildren { get; set; }

        /// <summary>
        /// <para>Specifies whether to calculate the total number of records that meet the filter conditions. By default, standard pagination calculates the total number, whereas cursor pagination does not.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NeedTotal")]
        [Validation(Required=false)]
        public bool? NeedTotal { get; set; }

        /// <summary>
        /// <para>The sort array.</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> OrderBy { get; set; }

        /// <summary>
        /// <para>The page number for standard pagination. The value starts from 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Page")]
        [Validation(Required=false)]
        public int? Page { get; set; }

        /// <summary>
        /// <para>The number of records per page. Default value: 20. The maximum value is 200 for standard pagination and 500 for cursor pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The pagination mode. offset queries by page number, and cursor queries by cursor. Default value: offset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>offset</para>
        /// </summary>
        [NameInMap("PaginationMode")]
        [Validation(Required=false)]
        public string PaginationMode { get; set; }

        /// <summary>
        /// <para>The array of public API field projections.</para>
        /// </summary>
        [NameInMap("Select")]
        [Validation(Required=false)]
        public List<string> Select { get; set; }

        /// <summary>
        /// <para>The name of the site content table. Use lowercase letters for the table name. The valid values depend on the operation. For example, products represents items.</para>
        /// 
        /// <b>Example:</b>
        /// <para>products</para>
        /// </summary>
        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
