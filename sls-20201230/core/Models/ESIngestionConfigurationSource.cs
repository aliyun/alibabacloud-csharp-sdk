// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ESIngestionConfigurationSource : TeaModel {
        /// <summary>
        /// <para>The service instance URL.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://es-cluster.example.com:9200">http://es-cluster.example.com:9200</a></para>
        /// </summary>
        [NameInMap("BootstrapServers")]
        [Validation(Required=false)]
        public string BootstrapServers { get; set; }

        /// <summary>
        /// <para>The import mode. Valid values: historical and incremental.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>incremental</para>
        /// </summary>
        [NameInMap("ConnectorMode")]
        [Validation(Required=false)]
        public string ConnectorMode { get; set; }

        /// <summary>
        /// <para>The end time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1742032800000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The Elasticsearch index list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my_application_logs</para>
        /// </summary>
        [NameInMap("Index")]
        [Validation(Required=false)]
        public string Index { get; set; }

        /// <summary>
        /// <para>The maximum data delay in seconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>300</para>
        /// </summary>
        [NameInMap("MaxDataDelaySec")]
        [Validation(Required=false)]
        public long? MaxDataDelaySec { get; set; }

        /// <summary>
        /// <para>The interval for checking new data, in seconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("MinFragRangeSec")]
        [Validation(Required=false)]
        public long? MinFragRangeSec { get; set; }

        /// <summary>
        /// <para>The Elasticsearch password.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Password</para>
        /// </summary>
        [NameInMap("Password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        /// <summary>
        /// <para>The Elasticsearch query.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;{&quot;match_all&quot;: {}}&quot;</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The start time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1736666800000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The time field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>@timestamp</para>
        /// </summary>
        [NameInMap("TimeFieldName")]
        [Validation(Required=false)]
        public string TimeFieldName { get; set; }

        /// <summary>
        /// <para>The time field format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>epochMillis</para>
        /// </summary>
        [NameInMap("TimeFormat")]
        [Validation(Required=false)]
        public string TimeFormat { get; set; }

        /// <summary>
        /// <para>The time zone of the time field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GMT+08:00</para>
        /// </summary>
        [NameInMap("TimeZone")]
        [Validation(Required=false)]
        public string TimeZone { get; set; }

        /// <summary>
        /// <para>The Elasticsearch username.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yourUsername</para>
        /// </summary>
        [NameInMap("Username")]
        [Validation(Required=false)]
        public string Username { get; set; }

        /// <summary>
        /// <para>The VPC-connected instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-nn5xxxxx</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
