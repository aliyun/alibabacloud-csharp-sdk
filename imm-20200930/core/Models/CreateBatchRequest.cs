// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class CreateBatchRequest : TeaModel {
        /// <summary>
        /// <para>The list of processing templates.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Actions")]
        [Validation(Required=false)]
        public List<CreateBatchRequestActions> Actions { get; set; }
        public class CreateBatchRequestActions : TeaModel {
            /// <summary>
            /// <para>The configuration of the fast-fail execution policy.</para>
            /// </summary>
            [NameInMap("FastFailPolicy")]
            [Validation(Required=false)]
            public FastFailPolicy FastFailPolicy { get; set; }

            /// <summary>
            /// <para>The name of the template.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>doc/convert</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The list of template parameters.</para>
            /// </summary>
            [NameInMap("Parameters")]
            [Validation(Required=false)]
            public List<string> Parameters { get; set; }

        }

        /// <summary>
        /// <para>The input datasource config.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public Input Input { get; set; }

        /// <summary>
        /// <para>The notification recipient. Multiple message middleware services are supported. For details about the asynchronous notification message format, select one of the following methods to accept messages. The usage methods are as follows:</para>
        /// <para>Activate and integrate the EventBridge event bus service in the same region as Intelligent Media Management (IMM) to obtain node information notifications promptly. For more information, see IMM events.
        /// Activate Message Service (MNS) in the same region as IMM and configure a subscribe relationship.</para>
        /// </summary>
        [NameInMap("Notification")]
        [Validation(Required=false)]
        public CreateBatchRequestNotification Notification { get; set; }
        public class CreateBatchRequestNotification : TeaModel {
            /// <summary>
            /// <para>The MNS notification parameter object.</para>
            /// </summary>
            [NameInMap("MNS")]
            [Validation(Required=false)]
            public MNS MNS { get; set; }

        }

        /// <summary>
        /// <para>The name of the project. For information about how to obtain the project name, see <a href="https://help.aliyun.com/document_detail/478153.html">Create a project</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-project</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The service role that grants IMM the permissions to access other cloud resources, such as OSS. Default value: AliyunIMMBatchTriggerRole.</para>
        /// <para>To use a custom service role, you can create a standard service role in the Resource Access Management (RAM) console and grant permissions to the role. For more information, see <a href="https://help.aliyun.com/document_detail/116800.html">Create a standard service role</a> and <a href="https://help.aliyun.com/document_detail/116147.html">Grant permissions to the role</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AliyunIMMBatchTriggerRole</para>
        /// </summary>
        [NameInMap("ServiceRole")]
        [Validation(Required=false)]
        public string ServiceRole { get; set; }

        /// <summary>
        /// <para>The custom tags used to search and filter asynchronous tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;key&quot;: &quot;val&quot;}</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public Dictionary<string, object> Tags { get; set; }

    }

}
