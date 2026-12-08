// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sophonsoar20220728.Models
{
    public class ConvertPlaybookRequest : TeaModel {
        /// <summary>
        /// <para>The language of the request and response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>zh</b> (default): Chinese.</para>
        /// </description></item>
        /// <item><description><para><b>en</b>: English.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The user ID used when an administrator switches to the perspective of another member.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13760*****718726</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

        /// <summary>
        /// <para>The view type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: the view of the current Alibaba Cloud account.</description></item>
        /// <item><description>1: the view of all accounts within the enterprise.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("RoleType")]
        [Validation(Required=false)]
        public string RoleType { get; set; }

        /// <summary>
        /// <para>The XML configuration of the playbook orchestration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <?xml version=\"1.0\" encoding=\"UTF-8\"?>
        /// <para>&lt;bpmn:definitions xmlns:xsi=&quot;<a href="http://www.w3.org/2001/XMLSchema-instance%5C">http://www.w3.org/2001/XMLSchema-instance\</a>&quot; xmlns:bpmn=&quot;<a href="http://www.omg.org/spec/BPMN/20100524/MODEL%5C">http://www.omg.org/spec/BPMN/20100524/MODEL\</a>&quot; xmlns:bpmndi=&quot;<a href="http://www.omg.org/spec/BPMN/20100524/DI%5C">http://www.omg.org/spec/BPMN/20100524/DI\</a>&quot; xmlns:dc=&quot;<a href="http://www.omg.org/spec/DD/20100524/DC%5C">http://www.omg.org/spec/DD/20100524/DC\</a>&quot; id=&quot;Definitions_1&quot; targetNamespace=&quot;<a href="http://bpmn.io/schema/bpmn%5C%22%3E">http://bpmn.io/schema/bpmn\&quot;&gt;</a>
        ///   &lt;bpmn:process id=&quot;Process_1&quot; isExecutable=&quot;false&quot;&gt;
        ///     &lt;bpmn:startEvent id=&quot;StartEvent_1&quot; /&gt;
        ///   </bpmn:process>
        ///   &lt;bpmndi:BPMNDiagram id=&quot;BPMNDiagram_1&quot;&gt;
        ///      &lt;bpmndi:BPMNPlane id=&quot;BPMNPlane_1&quot; bpmnElement=&quot;Process_1&quot;&gt;
        ///            &lt;bpmndi:BPMNShape id=&quot;_BPMNShape_StartEvent_2&quot; bpmnElement=&quot;StartEvent_1&quot;&gt;
        ///                    &lt;dc:Bounds x=&quot;173&quot; y=&quot;102&quot; width=&quot;36&quot; height=&quot;36&quot; /&gt;
        ///             </bpmndi:BPMNShape>
        ///      </bpmndi:BPMNPlane>
        ///   </bpmndi:BPMNDiagram>
        /// </bpmn:definitions></para>
        /// </summary>
        [NameInMap("Taskflow")]
        [Validation(Required=false)]
        public string Taskflow { get; set; }

    }

}
