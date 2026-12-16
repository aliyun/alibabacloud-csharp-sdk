// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CancelImageTestRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the image for which you want to cancel the test.</para>
        /// <list type="bullet">
        /// <item><description>If you omit <c>ProcessId</c>, the current test of the image is canceled. You can call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListImages">ListImages</a> operation to find the target image and confirm that <c>PagingInfo.ImageList[].PublishStage</c> is <c>Testing</c>.</description></item>
        /// <item><description>If you specify <c>ProcessId</c>, the specified test execution is canceled. Use the <c>Data.ProcessId</c> value returned when you call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/RunImageTest">RunImageTest</a> operation for the same image.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Custom_image_xxxx_xxxx</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The ID of the image test execution to cancel.</para>
        /// 
        /// <b>Example:</b>
        /// <para>582d4896-d224-413b-b883-239eeebe0bc5</para>
        /// </summary>
        [NameInMap("ProcessId")]
        [Validation(Required=false)]
        public string ProcessId { get; set; }

    }

}
