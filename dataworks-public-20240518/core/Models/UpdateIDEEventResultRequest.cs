// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateIDEEventResultRequest : TeaModel {
        /// <summary>
        /// <para>The check status of the extension for the current extension point event. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OK: The extension passes the check for the current extension point event.</description></item>
        /// <item><description>FAIL: The extension fails the check for the current extension point event. You must view and handle the error promptly to avoid affecting the normal execution of subsequent programs.</description></item>
        /// <item><description>WARN: The extension passes the check for the current extension point event, but a warning is generated.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("CheckResult")]
        [Validation(Required=false)]
        public string CheckResult { get; set; }

        /// <summary>
        /// <para>The summary information of the check performed by the extension on the current extension point event. This information is displayed on your current development page. When a warning is generated or the check fails, you can use this summary information to quickly locate the cause.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Succeeded</para>
        /// </summary>
        [NameInMap("CheckResultTip")]
        [Validation(Required=false)]
        public string CheckResultTip { get; set; }

        /// <summary>
        /// <para>The unique identifier of the extension. You can log on to the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a> and go to the Extensions tab of the Open Platform to view the identifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8abcb91f-d266-4073-b907-2ed670378ed1</para>
        /// </summary>
        [NameInMap("ExtensionCode")]
        [Validation(Required=false)]
        public string ExtensionCode { get; set; }

        /// <summary>
        /// <para>The message ID of the DataWorks open message. After an extension point event is triggered, you can obtain the message ID from the received event message.</para>
        /// <para>&lt;props=&quot;china&quot;&gt;For the message format, refer to <a href="https://help.aliyun.com/document_detail/215367.html">Message format</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8abcb91f-d266-4073-b907-2ed670378ed1</para>
        /// </summary>
        [NameInMap("MessageId")]
        [Validation(Required=false)]
        public string MessageId { get; set; }

    }

}
