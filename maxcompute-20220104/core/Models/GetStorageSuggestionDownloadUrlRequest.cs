// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetStorageSuggestionDownloadUrlRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to sort the results in ascending order based on the specified field. Default value: false, which indicates descending order.</para>
        /// </summary>
        [NameInMap("ascOrder")]
        [Validation(Required=false)]
        public bool? AscOrder { get; set; }

        /// <summary>
        /// <para>The number of days of inactivity before data is transitioned to long-term storage. A value of -1 indicates that this rule is disabled. If both thresholds are set to -1, platform suggestions are exported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>180</para>
        /// </summary>
        [NameInMap("dayToLongTerm")]
        [Validation(Required=false)]
        public int? DayToLongTerm { get; set; }

        /// <summary>
        /// <para>The number of days of inactivity before data is transitioned to low-frequency storage. A value of -1 indicates that this rule is disabled. If both rules are enabled, the long-term threshold must be greater than the low-frequency threshold.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("dayToLowFrequency")]
        [Validation(Required=false)]
        public int? DayToLowFrequency { get; set; }

        /// <summary>
        /// <para>The field used for sorting. Default value: savedPrice. Platform suggestions can be sorted by size, price, suggestedPrice, savedPrice, lastAccessTime, or createTime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>savedPrice</para>
        /// </summary>
        [NameInMap("orderColumn")]
        [Validation(Required=false)]
        public string OrderColumn { get; set; }

        /// <summary>
        /// <para>The prefix of the partition name or partition expression. If omitted, all partitions are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ds=20260101</para>
        /// </summary>
        [NameInMap("partition")]
        [Validation(Required=false)]
        public string Partition { get; set; }

        /// <summary>
        /// <para>The schema to which the table belongs. Default value: default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("schema")]
        [Validation(Required=false)]
        public string Schema { get; set; }

        /// <summary>
        /// <para>The suggested storage type. Valid values: standard, lowfrequency, and longterm.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lowfrequency</para>
        /// </summary>
        [NameInMap("suggestType")]
        [Validation(Required=false)]
        public string SuggestType { get; set; }

        /// <summary>
        /// <para>The prefix of the table name. If omitted, all tables are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales</para>
        /// </summary>
        [NameInMap("table")]
        [Validation(Required=false)]
        public string Table { get; set; }

        /// <summary>
        /// <para>The current storage type. Valid values: standard, lowfrequency, and longterm.</para>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>Specifies whether to return an OSS download URL that uses a VPC endpoint. Default value: false.</para>
        /// </summary>
        [NameInMap("useVpcEndpoint")]
        [Validation(Required=false)]
        public bool? UseVpcEndpoint { get; set; }

    }

}
