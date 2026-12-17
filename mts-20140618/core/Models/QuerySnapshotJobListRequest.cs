// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class QuerySnapshotJobListRequest : TeaModel {
        /// <summary>
        /// <para>The latest time when the snapshot job was created.</para>
        /// <list type="bullet">
        /// <item><description>Specify the time in the ISO 8601 standard. The time must be in UTC.</description></item>
        /// <item><description>Format: YYYY-MM-DDThh:mm:ssZ.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2014-01-12T12:00:00Z</para>
        /// </summary>
        [NameInMap("EndOfJobCreatedTimeRange")]
        [Validation(Required=false)]
        public string EndOfJobCreatedTimeRange { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return on each page in a paging query.</para>
        /// <list type="bullet">
        /// <item><description>Valid values: <b>[1,300]</b>.</description></item>
        /// <item><description>Default value: <b>30</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("MaximumPageSize")]
        [Validation(Required=false)]
        public long? MaximumPageSize { get; set; }

        /// <summary>
        /// <para>The token for the next page, which is a 32-character UUID.</para>
        /// <list type="bullet">
        /// <item><description>If the query results exceed one page, the NextPageToken parameter is returned and updated for each query. Use the returned token in the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cc6cbef8e8d5481ca536f5d2a466****</para>
        /// </summary>
        [NameInMap("NextPageToken")]
        [Validation(Required=false)]
        public string NextPageToken { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the MPS queue. For more information, see <a href="https://help.aliyun.com/document_detail/29197.html">Terms</a>.</para>
        /// <list type="bullet">
        /// <item><description>Valid values: You can query and create MPS queues from the <a href="https://mps.console.aliyun.com/overview">MPS console</a> by choosing <b>Global Settings</b> &gt; <b>Pipelines</b>.</description></item>
        /// <item><description>If you require asynchronous notifications, bind an MNS message to the MPS queue. For more information, see &lt;props=&quot;china&quot;&gt;<a href="https://help.aliyun.com/document_detail/42618.html">Receive message notifications</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/apsaravideo-for-media-processing/latest/receive-message-notifications">Receive message notifications</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>b11c171cced04565b1f38f1ecc39****</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The list of snapshot job IDs.</para>
        /// <list type="bullet">
        /// <item><description>You can query up to <b>10</b> snapshot jobs at a time. Separate multiple IDs with commas (,). </description></item>
        /// <item><description>You can obtain the IDs from the <a href="https://mps.console.aliyun.com/overview">MPS console</a> by choosing <b>Job Management</b> &gt; <b>Snapshots</b>, or from the response parameters of the <a href="https://help.aliyun.com/document_detail/602857.html">Submit a snapshot job</a> operation.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>72dfa5e679ab4be9a3ed9974c736****</para>
        /// </summary>
        [NameInMap("SnapshotJobIds")]
        [Validation(Required=false)]
        public string SnapshotJobIds { get; set; }

        /// <summary>
        /// <para>The earliest time when the snapshot job was created.</para>
        /// <list type="bullet">
        /// <item><description>Specify the time in the ISO 8601 standard. The time must be in UTC.</description></item>
        /// <item><description>Format: YYYY-MM-DDThh:mm:ssZ.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2014-01-10T12:00:00Z</para>
        /// </summary>
        [NameInMap("StartOfJobCreatedTimeRange")]
        [Validation(Required=false)]
        public string StartOfJobCreatedTimeRange { get; set; }

        /// <summary>
        /// <para>The snapshot status to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Submitted</b>: submitted</description></item>
        /// <item><description><b>Snapshoting</b>: in progress</description></item>
        /// <item><description><b>Success</b>: successful</description></item>
        /// <item><description><b>Fail</b>: failed</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Snapshoting</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
