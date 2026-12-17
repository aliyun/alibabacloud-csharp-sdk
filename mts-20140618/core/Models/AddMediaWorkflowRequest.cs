// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class AddMediaWorkflowRequest : TeaModel {
        /// <summary>
        /// <para>The name of the media workflow.</para>
        /// <list type="bullet">
        /// <item><description>It cannot be an empty string.</description></item>
        /// <item><description>Workflow names must be unique within the same account.</description></item>
        /// <item><description>It can be up to 64 characters in length.</description></item>
        /// <item><description>It must be encoded in UTF-8.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mediaworkflow-example</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The topology of the media workflow. The value is a JSON object that includes the activity list and activity dependencies. For more information, see the <b>Topology example</b> section below. </para>
        /// <remarks>
        /// <para>The region of OSS must be the same as the region of ApsaraVideo Media Processing.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Topology")]
        [Validation(Required=false)]
        public string Topology { get; set; }

        /// <summary>
        /// <para>The trigger mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>OssAutoTrigger</b>: automatically triggered.</para>
        /// </description></item>
        /// <item><description><para><b>NotInAuto</b>: not automatically triggered.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OssAutoTrigger</para>
        /// </summary>
        [NameInMap("TriggerMode")]
        [Validation(Required=false)]
        public string TriggerMode { get; set; }

    }

}
