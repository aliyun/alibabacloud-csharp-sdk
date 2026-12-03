// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListStorageTablesInfoShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to sort the results in ascending order when orderColumn is specified. A value of true indicates ascending order, and a value of false indicates descending order. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ascOrder")]
        [Validation(Required=false)]
        public bool? AscOrder { get; set; }

        /// <summary>
        /// <para>The statistical snapshot date. The format is yyyyMMdd. The date must be earlier than the current day.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20251125</para>
        /// </summary>
        [NameInMap("date")]
        [Validation(Required=false)]
        public string Date { get; set; }

        /// <summary>
        /// <para>The field used for sorting. Valid values: totalStorageFileCount, totalStorage, standardStorageFileCount, standardStorage, longTermStorageFileCount, longTermStorage, lowFreqStorageFileCount, lowFreqStorage, totalFrequency, and totalInputAmount. If this parameter is not specified, no sorting is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>totalStorage</para>
        /// </summary>
        [NameInMap("orderColumn")]
        [Validation(Required=false)]
        public string OrderColumn { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10. Maximum value: 100. If the value exceeds 100, it is processed as 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The number of days to look back for calculating the total storage change rate. The value must be greater than 0. Default value: 1. For example, a value of 7 indicates that the storage usage on the statistical date is compared with the snapshot from 7 days ago.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("recentDays")]
        [Validation(Required=false)]
        public int? RecentDays { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The name of the schema to query. If this parameter is not specified, the default schema is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("schema")]
        [Validation(Required=false)]
        public string Schema { get; set; }

        /// <summary>
        /// <para>The table name prefix used to filter tables by name. For example, sales matches tables whose names start with sales.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales</para>
        /// </summary>
        [NameInMap("tablePrefix")]
        [Validation(Required=false)]
        public string TablePrefix { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can view the tenant ID by logging on to the MaxCompute console and choosing <b>Tenant Management</b> &gt; <b>Tenant Properties</b> in the left-side navigation pane.</para>
        /// 
        /// <b>Example:</b>
        /// <para>28074710977****</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

        /// <summary>
        /// <para>The storage type filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>standardStorage: standard storage</description></item>
        /// <item><description>lowFreqStorage: infrequent access storage</description></item>
        /// <item><description>longTermStorage: long-term storage</description></item>
        /// <item><description>mixedStorage: mixed storage
        /// If this parameter is not specified, tables are not filtered by storage type.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("types")]
        [Validation(Required=false)]
        public string TypesShrink { get; set; }

    }

}
