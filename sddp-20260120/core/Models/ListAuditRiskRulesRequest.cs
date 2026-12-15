// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sddp20260120.Models
{
    public class ListAuditRiskRulesRequest : TeaModel {
        /// <summary>
        /// <para>The alert source used for filtering. Valid values: <c>DSC</c> (audit alerts) and <c>DSC_SLOW_SQL</c> (slow query logs).</para>
        /// 
        /// <b>Example:</b>
        /// <para>DSC</para>
        /// </summary>
        [NameInMap("AlarmSource")]
        [Validation(Required=false)]
        public string AlarmSource { get; set; }

        /// <summary>
        /// <para>The page number to query. The starting value and default value are both <c>1</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The end time for filtering by handling time. The value is a UNIX timestamp in milliseconds. Only records with a handling time less than this value are matched.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794441600000</para>
        /// </summary>
        [NameInMap("HandleEndTime")]
        [Validation(Required=false)]
        public long? HandleEndTime { get; set; }

        /// <summary>
        /// <para>The start time for filtering by handling time. The value is a UNIX timestamp in milliseconds. Only records with a handling time greater than or equal to this value are matched.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794355200000</para>
        /// </summary>
        [NameInMap("HandleStartTime")]
        [Validation(Required=false)]
        public long? HandleStartTime { get; set; }

        /// <summary>
        /// <para>The risk handling status used for filtering. Valid values: <c>UNPROCESSED</c> (unhandled), <c>PROCESSING</c> (handling), <c>PROCESSED</c> (handled), <c>PART_PROCESSED</c> (partially handled), and <c>FAIL_PROCESSED</c> (handling failed).</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROCESSED</para>
        /// </summary>
        [NameInMap("HandleStatus")]
        [Validation(Required=false)]
        public string HandleStatus { get; set; }

        /// <summary>
        /// <para>The ID of the asset instance used for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-2ze1abcdefgh****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The number of rule records returned per page. Default value: <c>10</c>. Maximum value: <c>50</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The code of the cloud service used for filtering. Valid values: <c>ODPS</c>, <c>OSS</c>, <c>ADS</c>, <c>OTS</c>, <c>RDS</c>, <c>SelfDB</c>, <c>DRDS</c>, <c>POLARDB</c>, <c>GPDB</c>, <c>OB</c>, <c>MongoDB</c>, <c>PPAS</c>, <c>DataHub</c>, <c>CDP</c>, <c>DbAudit</c>, <c>DataWorks</c>, <c>Redis</c>, <c>Dataphin</c>, <c>PolarDBX2</c>, <c>SLS</c>, <c>CPFS</c>, <c>Lindorm</c>, <c>AiAgent</c>, and <c>NAS</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ODPS</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The ID of the rule category used for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9</para>
        /// </summary>
        [NameInMap("RuleCategoryId")]
        [Validation(Required=false)]
        public int? RuleCategoryId { get; set; }

        /// <summary>
        /// <para>The IDs of the rule categories used for filtering. Separate multiple IDs with commas (<c>,</c>). Example: <c>14,9</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>14,9</para>
        /// </summary>
        [NameInMap("RuleCategoryIds")]
        [Validation(Required=false)]
        public string RuleCategoryIds { get; set; }

        /// <summary>
        /// <para>The ID of the audit risk rule to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("RuleId")]
        [Validation(Required=false)]
        public long? RuleId { get; set; }

        /// <summary>
        /// <para>The name of the audit risk rule used for filtering. Fuzzy search is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Anomalous operation</para>
        /// </summary>
        [NameInMap("RuleName")]
        [Validation(Required=false)]
        public string RuleName { get; set; }

        /// <summary>
        /// <para>The risk level code used for filtering. Valid values: <c>1</c> (low risk), <c>2</c> (medium risk), and <c>3</c> (high risk).</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("WarnLevel")]
        [Validation(Required=false)]
        public int? WarnLevel { get; set; }

        /// <summary>
        /// <para>The English name of the risk level used for filtering. Valid values: <c>Low</c> (low risk), <c>Middle</c> (medium risk), and <c>High</c> (high risk).</para>
        /// 
        /// <b>Example:</b>
        /// <para>High</para>
        /// </summary>
        [NameInMap("WarnLevelName")]
        [Validation(Required=false)]
        public string WarnLevelName { get; set; }

    }

}
