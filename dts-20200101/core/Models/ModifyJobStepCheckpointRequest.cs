// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class ModifyJobStepCheckpointRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data migration, data synchronization, or change tracking task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>l5512es7w15****</para>
        /// </summary>
        [NameInMap("DtsJobId")]
        [Validation(Required=false)]
        public string DtsJobId { get; set; }

        /// <summary>
        /// <para>The ID of the task step, which is the ID of the <b>synchronization</b> step returned by the ListJobStep operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wn3z4ukia9wi9xu_0004_0000</para>
        /// </summary>
        [NameInMap("JobStepId")]
        [Validation(Required=false)]
        public string JobStepId { get; set; }

        /// <summary>
        /// <para>The timestamp in seconds for the new checkpoint. The new checkpoint must be within the timestamp range of the incremental data collection step.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1760406***</para>
        /// </summary>
        [NameInMap("NewCheckPoint")]
        [Validation(Required=false)]
        public long? NewCheckPoint { get; set; }

        /// <summary>
        /// <para>The region where the DTS instance resides.</para>
        /// <remarks>
        /// <para>For the regions supported by dedicated clusters, see <a href="https://help.aliyun.com/document_detail/417481.html">DTS dedicated clusters</a>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aek2ilvoxlrd***</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

    }

}
