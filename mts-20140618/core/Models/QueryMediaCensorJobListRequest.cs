// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class QueryMediaCensorJobListRequest : TeaModel {
        /// <summary>
        /// <para>The latest time when the job was created.</para>
        /// <list type="bullet">
        /// <item><description>Specify the time in the ISO 8601 standard. The time must be in UTC.</description></item>
        /// <item><description>Format: YYYY-MM-DDThh:mm:ssZ.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2022-02-14T02:16:07Z</para>
        /// </summary>
        [NameInMap("EndOfJobCreatedTimeRange")]
        [Validation(Required=false)]
        public string EndOfJobCreatedTimeRange { get; set; }

        /// <summary>
        /// <para>The IDs of the content moderation jobs. You can obtain the IDs from the response parameters of the <a href="https://help.aliyun.com/document_detail/91779.html">Submit content moderation jobs</a> operation. Separate multiple IDs with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>fa9c34be3bcf42919ac4d1775239****,78dc866518b843259669df58ed30****</para>
        /// </summary>
        [NameInMap("JobIds")]
        [Validation(Required=false)]
        public string JobIds { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per page.</para>
        /// <list type="bullet">
        /// <item><description>Default value: <b>30</b>.</description></item>
        /// <item><description>Valid values: <b>1 to 300</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaximumPageSize")]
        [Validation(Required=false)]
        public long? MaximumPageSize { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page. Leave this parameter empty for the first request. The token is returned after the first query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>79aff3eee82242e092899db5f669****</para>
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
        /// <para>The ID of the MPS queue. You can obtain the ID by choosing <b>Global Settings</b> &gt; <b>MPS Queues and Callbacks</b> in the <a href="https://mps.console.aliyun.com/overview"><b>ApsaraVideo Media Processing console</b></a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c5b30b7c0d0e4a0abde1d5f9e751****</para>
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
        /// <para>The earliest time when the job was created.</para>
        /// <list type="bullet">
        /// <item><description>Specify the time in the ISO 8601 standard. The time must be in UTC.</description></item>
        /// <item><description>Format: YYYY-MM-DDThh:mm:ssZ.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2021-12-22T03:48:05Z</para>
        /// </summary>
        [NameInMap("StartOfJobCreatedTimeRange")]
        [Validation(Required=false)]
        public string StartOfJobCreatedTimeRange { get; set; }

        /// <summary>
        /// <para>The status of the jobs to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>All</b>: All statuses.</para>
        /// </description></item>
        /// <item><description><para><b>Queuing</b>: Queuing.</para>
        /// </description></item>
        /// <item><description><para><b>Analysing</b>: Analyzing.</para>
        /// </description></item>
        /// <item><description><para><b>Fail</b>: Failed.</para>
        /// </description></item>
        /// <item><description><para><b>Success</b>: Succeeded.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>All</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
