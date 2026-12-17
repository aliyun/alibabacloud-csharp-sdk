// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class UpdateMediaWorkflowRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the media workflow to be updated. You can obtain the ID by choosing <b>MPS console</b> &gt; <b>Workflow management</b> &gt; <b>Workflow settings</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6307eb0d3f85477882d205aa040f****</para>
        /// </summary>
        [NameInMap("MediaWorkflowId")]
        [Validation(Required=false)]
        public string MediaWorkflowId { get; set; }

        /// <summary>
        /// <para>The name of the media workflow.</para>
        /// <list type="bullet">
        /// <item><description>The name cannot be an empty string.</description></item>
        /// <item><description>The name must be unique within the same account.</description></item>
        /// <item><description>The name can be up to 64 characters in length.</description></item>
        /// <item><description>The name must be encoded in UTF-8.</description></item>
        /// </list>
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
        /// <para>The updated topology of the media workflow. The value is a JSON object that includes the list of activities and activity dependencies. </para>
        /// <remarks>
        /// <para>The region of the OSS bucket must be the same as the region where MPS is deployed.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;Activities&quot;: {
        ///             &quot;Act-Start&quot;: {
        ///                   &quot;Parameters&quot;: {
        ///                         &quot;PipelineId&quot;: &quot;130266f58161436a80bf07cb12c8****&quot;,
        ///                         &quot;InputFile&quot;: &quot;{&quot;Bucket&quot;: &quot;example-bucket-<b><b>&quot;,&quot;Location&quot;: &quot;cn-shanghai&quot;}&quot;
        ///                   },
        ///                   &quot;Type&quot;: &quot;Start&quot;
        ///             },
        ///             &quot;Act-Report&quot;: {
        ///                   &quot;Parameters&quot;: {},
        ///                   &quot;Type&quot;: &quot;Report&quot;
        ///             },
        ///             &quot;Act-Transcode-M3U8&quot;: {
        ///                   &quot;Parameters&quot;: {
        ///                         &quot;Outputs&quot;: &quot;[{&quot;Object&quot;:&quot;transcode/{ObjectPrefix}{FileName}&quot;,&quot;TemplateId&quot;: &quot;957d1719ee85ed6527b90cf62726</b></b>&quot;}]&quot;,
        ///                         &quot;OutputBucket&quot;: &quot;example-bucket-****&quot;,
        ///                         &quot;OutputLocation&quot;: &quot;cn-shanghai&quot;
        ///                   },
        ///                   &quot;Type&quot;: &quot;Transcode&quot;
        ///             }
        ///       },
        ///       &quot;Dependencies&quot;: {
        ///             &quot;Act-Start&quot;: [
        ///                   &quot;Act-Transcode-M3U8&quot;
        ///             ],
        ///             &quot;Act-Report&quot;: [],
        ///             &quot;Act-Transcode-M3U8&quot;: [
        ///                   &quot;Act-Report&quot;
        ///             ]
        ///       }
        /// }</para>
        /// </summary>
        [NameInMap("Topology")]
        [Validation(Required=false)]
        public string Topology { get; set; }

        /// <summary>
        /// <para>The trigger mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OssAutoTrigger: Automatically triggers the workflow.</description></item>
        /// <item><description>NotInAuto: Does not automatically trigger the workflow.</description></item>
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
